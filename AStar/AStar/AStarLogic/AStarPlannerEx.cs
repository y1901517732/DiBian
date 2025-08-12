using UnityEngine;
using System.Collections.Generic;
using System.Diagnostics;
using SimpleAI.Navigation;

namespace SimpleAI.Planning
{
	public class AStarPlannerEx
	{
		public enum ePlanStatus
		{
			kInvalid = -1,
			kPlanning,
			kPlanSucceeded,
			kPlanFailed
		};

		//执行状态
		ePlanStatus m_planStatus = ePlanStatus.kInvalid;
		//最大node数量
		int m_maxNumberOfNodes = 50000;
		//可用节点
		BinaryHeap<PathNode> m_openNodes;
		//路径node缓冲池
		PathNodePool m_nodePool;
		//从缓存池中得到的节点
		Dictionary<int, PathNodePool.Node> m_expandedNodes;
		//起始点node
		PathNode m_startNode;
		//目标点node
		PathNode m_goalNode;
		//寻路点列表
		List<PathNode> m_solution;
		//cut by jiabin
		//SuccessCondition m_successCondition;
		ReachedGoalNode_SuccessCondition m_reachedGoalNodeSuccessCondition;    // Ideally this would be stored outside the planner.
        Vector3 mBeginPos = Vector3.zero;
        Vector3 mEndPos = Vector3.zero;

        public AStarPlannerEx()
		{
			m_openNodes = new BinaryHeap<PathNode>();
			m_openNodes.Capacity = m_maxNumberOfNodes;
			m_nodePool = new PathNodePool(m_maxNumberOfNodes);
			m_expandedNodes = new Dictionary<int, PathNodePool.Node>(m_maxNumberOfNodes);
			m_solution = new List<PathNode>();
			m_reachedGoalNodeSuccessCondition = new ReachedGoalNode_SuccessCondition();
		}

		public bool HasPlanSucceeded()
		{
			return (m_planStatus == ePlanStatus.kPlanSucceeded);
		}

		public bool HasPlanFailed()
		{
			return (m_planStatus == ePlanStatus.kPlanFailed);
		}

		public bool HasPlanCompleted()
		{
			return (m_planStatus == ePlanStatus.kPlanFailed || m_planStatus == ePlanStatus.kPlanSucceeded);
		}

        public bool IsPlanInvalid()
        {
            return (m_planStatus == ePlanStatus.kInvalid);
        }        

        public List<PathNode> Solution
		{
			get { return m_solution; }
		}

        public Vector3[] GetRoughPath()
        {
            if(m_solution==null || m_solution.Count<=0)
            {
                return null;
            }
            Vector3[] pathPoints = new Vector3[m_solution.Count+1];
            for (int i = 0; i < m_solution.Count; i++)
            {
                pathPoints[i] = SimpleWorld.Instance.GetPosByIndex(m_solution[i].Index);
            }
            pathPoints[m_solution.Count] = mEndPos;
            return pathPoints;
        }


        public void Update(int numCyclesToConsume)
		{
			if (m_planStatus != ePlanStatus.kPlanning)
			{
				return;
			}

			int numCyclesConsumed = 0;

			while (numCyclesConsumed < numCyclesToConsume)
			{
				m_planStatus = RunSingleAStarCycle();
				numCyclesConsumed++;
				if (m_planStatus == ePlanStatus.kPlanFailed)
				{
					break;
				}
				else if (m_planStatus == ePlanStatus.kPlanSucceeded)
				{
					break;
				}
			}
		}

		//设置起点和终点
		public void StartANewPlan(Vector3 beginPos, Vector3 endPos)
		{
            //AStarDebug.DebugCube("StartANewPlan_begin", beginPos);
            //AStarDebug.DebugCube("StartANewPlan_end", endPos);
            mBeginPos = beginPos;
            mEndPos = endPos;
            bool bBlock = SimpleWorld.Instance.IsBlocked(beginPos);
			if (bBlock)
			{
#if UNITY_EDITOR
                GameLog.Error("findpathing start position is block. position: " + beginPos);
#endif
                m_planStatus = ePlanStatus.kPlanFailed;
				return;
			}

            /*//检测路障重新设置结束坐标
            
            if (Vector3.Distance(FacadeGlobal.SimpleWorld.Move(beginPos, endPos - beginPos), endPos) <= 0.1)
            {
#if UNITY_EDITOR
                GameLog.ErrorFormat("findpathing start position is block. position:{0}", beginPos);
#endif
                m_planStatus = ePlanStatus.kPlanFailed;
                return;
            }*/

            bBlock = SimpleWorld.Instance.IsBlocked(endPos);
			if (bBlock)
			{
#if UNITY_EDITOR
                GameLog.Error("findpathing end position is block. position:"+endPos);
#endif
                m_planStatus = ePlanStatus.kPlanFailed;
				return;
			} 
			//modify by jiabin初始点是阻挡就直接失败
//			else
//			{
				
//			    Vector3 dir = beginPos - endPos;
//			    Vector3 validBeginPos = SimpleWorld.GetInstance().GetFinalPos(endPos, dir, dir.sqrMagnitude, 1.0f);
//				Vector3 deltaBegin = validBeginPos - beginPos;
//				if (deltaBegin.magnitude > Common.ConstValue.FindPathMaxCorrect)
//				{
//					// 跟起始点距离太远就算了，直接就找不到吧;
//					//validBeginPos = beginPos;
//					m_planStatus = ePlanStatus.kPlanFailed;
//					return;
//				}
//			    startNodeIndex = SimpleWorld.GetInstance().GetIndexByPos(validBeginPos);
//				m_planStatus = ePlanStatus.kPlanFailed;
//				return;
//			}
            int startNodeIndex = SimpleWorld.Instance.GetIndexByPos(beginPos);
            int goalNodeIndex = SimpleWorld.Instance.GetIndexByPos(endPos);
			StartANewPlanIndex(startNodeIndex, goalNodeIndex);
		}

		//设置起点和终点的角标
		private void StartANewPlanIndex(int startNodeIndex, int goalNodeIndex)
		{
			if (startNodeIndex == PathNode.kInvalidIndex || goalNodeIndex == PathNode.kInvalidIndex)
			{
#if UNITY_EDITOR
                GameLog.Error("findpathing startNodeIndex or goalNodeIndex is invalid.");
#endif
                m_planStatus = ePlanStatus.kPlanFailed;
				return;
			}

			m_nodePool.Clear();
			m_openNodes.Clear();
			m_solution.Clear();
			m_expandedNodes.Clear();

			// Set the new data
			m_startNode = GetNode(startNodeIndex).Item;
			m_goalNode = GetNode(goalNodeIndex).Item;

			// Initialize the success condition
			m_reachedGoalNodeSuccessCondition.Awake(m_goalNode);

			//cut by jiabin
			//m_successCondition = m_reachedGoalNodeSuccessCondition;

			// Put the start node on the open list
			m_startNode.G = 0.0f;
            m_startNode.H = SimpleWorld.Instance.GetHCost(m_startNode.Index, m_goalNode.Index);
			m_startNode.F = m_startNode.G + m_startNode.H;
			m_startNode.Parent = null;
			OpenNode(m_startNode);

			m_planStatus = ePlanStatus.kPlanning;
		}

        public void Clear()
        {
            //todo: 这里可以清空 m_nodePool m_openNodes m_solution m_expandedNodes 等 [liudong]
            m_planStatus = ePlanStatus.kInvalid;
        }
        
		protected ePlanStatus RunSingleAStarCycle()
		{
			if (m_openNodes.Count == 0)
			{
				return ePlanStatus.kPlanFailed;
			}

			PathNode currentNode = m_openNodes.Remove();
			if (currentNode == null)
			{
				return ePlanStatus.kPlanFailed;
			}
			CloseNode(currentNode);

			//看是否已经到目标点了
			if (PlanSucceeded(currentNode))
			{
				ConstructSolution();
				return ePlanStatus.kPlanSucceeded;
			}
			else if (PlanFailed(currentNode))
			{
				return ePlanStatus.kPlanFailed;
			}

			int[] neighbors = null;
			//得到其邻居节点
            int numNeighbors = SimpleWorld.Instance.GetNeighbors(currentNode.Index, ref neighbors);
			for (int i = 0; i < numNeighbors; i++)
			{
				float actualCostFromCurrentNodeToNeighbor, testCost;
				int neighborIndex = neighbors[i];
				if (neighborIndex == PathNode.kInvalidIndex)
				{
					continue;
				}

				PathNodePool.Node neighbor = GetNode(neighborIndex);

				if (m_expandedNodes.Count == m_maxNumberOfNodes)
				{
#if UNITY_EDITOR
					GameLog.Warn("Pathplan failed because it reached the max node count. Try increasing " +
							 "the Max Number Of Nodes Per Planner variable on the PathManager, through " +
							 "the Inspector window.");
#endif
					return ePlanStatus.kPlanFailed;
				}

				switch (neighbor.Item.State)
				{
					case PathNode.eState.kBlocked:
					case PathNode.eState.kClosed:
						// Case 1: Ignore
						continue;

					case PathNode.eState.kUnvisited:
						// Case 2: Add to open list
						RecordParentNodeAndPathCosts(neighbor.Item, currentNode);
						OpenNode(neighbor.Item);
						break;

					case PathNode.eState.kOpen:
						// Case 3: Update scores
                        actualCostFromCurrentNodeToNeighbor = SimpleWorld.Instance.GetGCost(currentNode.Index, neighbor.Item.Index);
						testCost = currentNode.G + actualCostFromCurrentNodeToNeighbor;
						if (testCost < neighbor.Item.G)
						{
							RecordParentNodeAndPathCosts(neighbor.Item, currentNode);
							//// Maintain the heap property.
							//m_openNodes.Remove(neighbor.Item);
							//m_openNodes.Add(neighbor.Item);
						}

						break;

					default:
						System.Diagnostics.Debug.Assert(false, "PathNode is in an invalid state when running a single cycle of A*");
						break;
				};
			}

			return ePlanStatus.kPlanning;
		}

		//记录该节点的权值和父节点
		protected void RecordParentNodeAndPathCosts(PathNode node, PathNode parentNode)
		{
            node.ParentDirection = SimpleWorld.Instance.GetNeighborDirection(parentNode.Index, node.Index);
			if (node.ParentDirection != parentNode.ParentDirection)
			{
                node.G = parentNode.G + SimpleWorld.Instance.GetGCost(parentNode.Index, node.Index) + 0.5f;
			}
			else
			{
                node.G = parentNode.G + SimpleWorld.Instance.GetGCost(parentNode.Index, node.Index);
			}
			//if (parentNode.ParentDirection != null) 
			//{
			//	if (node.ParentDirection != parentNode.ParentDirection)
			//	{
			//		node.G = parentNode.G + SimpleWorld.GetInstance().GetGCost(parentNode.Index, node.Index) + 0.45f;
			//	}
			//	else
			//	{
			//		node.G = parentNode.G + SimpleWorld.GetInstance().GetGCost(parentNode.Index, node.Index);
			//	}
			//}
			//else 
			//{
			//	node.G = parentNode.G + SimpleWorld.GetInstance().GetGCost(parentNode.Index, node.Index);
			//}

            node.H = SimpleWorld.Instance.GetHCost(node.Index, m_goalNode.Index);
			node.F = node.G + node.H;
			node.Parent = parentNode;

		}

		//从nodePool中得到相应的节点
		protected PathNodePool.Node GetNode(int nodeIndex)

		{
			PathNodePool.Node node;
			if (!m_expandedNodes.TryGetValue(nodeIndex, out node))
			{
				node = CreateNode(nodeIndex);
			}
			return node;
		}
		//是否寻路失败
		protected bool PlanFailed(PathNode currentNode)
		{
			if (currentNode == m_startNode)
			{
				return false;
			}

			if (m_openNodes.Count == m_maxNumberOfNodes)
			{
				GameLog.Warn("Pathplan failed because it reached the max node count. Try increasing " +
											 "the Max Number Of Nodes Per Planner variable on the PathManager, through " +
											 "the Inspector window.");
				return true;
			}

			return false;
		}

		//从后向前把所有节点存到m_solution列表中
		protected void ConstructSolution()
		{
			for (PathNode nextNode = m_goalNode; nextNode != m_startNode; nextNode = nextNode.Parent)
			{
				m_solution.Insert(0, nextNode);
			}

			m_solution.Insert(0, m_startNode);
		}
		//是否已经到终点
		protected bool PlanSucceeded(PathNode currentNode)
		{
			bool t_success = m_reachedGoalNodeSuccessCondition.Evaluate (currentNode);
			if (t_success) 
			{
				return true;
			}
			if (!PathManager.s_Use_PrecisionSeeking) 
			{
				
				//GameLog.Error ("s_Use_PrecisionSeeking:"+PathManager.s_Use_PrecisionSeeking.ToString());
				int[] neighbors = null;
                int numNeighbors = SimpleWorld.Instance.GetEndNeighbors(currentNode.Index, ref neighbors);
				for (int i = 0; i < numNeighbors; i++) 
				{
                    if (SimpleWorld.Instance.IsBlocked(neighbors[i])) 
					{
						continue;
					}
					if (neighbors[i] == PathNode.kInvalidIndex)
					{
						continue;
					}
                    if (SimpleWorld.Instance.GetDistance(neighbors[i], m_goalNode.Index) < 1.1f)
					{
						PathNodePool.Node neighbor = GetNode(neighbors [i]);
						neighbor.Item.Parent = currentNode;
						m_goalNode = neighbor.Item;
						return true;		
					}
				}
			}
			return false;
			// cut by jiabin
			//return m_successCondition.Evaluate(currentNode);
		}

		//从缓存池里得到一个新的node并根据index设置其状态
		protected PathNodePool.Node CreateNode(int nodeIndex)
		{
			//System.Diagnostics.Debug.Assert(m_nodePool.ActiveCount == m_expandedNodes.Count);
			if (m_nodePool.ActiveCount != m_expandedNodes.Count)
			{
				GameLog.Error("m_nodePool.ActiveCount == " + m_nodePool.ActiveCount + " m_expandedNodes.Count === " + m_expandedNodes.Count);
			}
			PathNodePool.Node newNode = m_nodePool.Get();
			m_expandedNodes[nodeIndex] = newNode;
			PathNode.eState nodeState = PathNode.eState.kUnvisited;
            if (SimpleWorld.Instance.IsBlocked(nodeIndex, SimpleWorld.m_bflag))
			{
				nodeState = PathNode.eState.kBlocked;
			}
			newNode.Item.Awake(nodeIndex, nodeState);

			if (m_nodePool.ActiveCount != m_expandedNodes.Count)
			{
				GameLog.Error("m_nodePool.ActiveCount == " + m_nodePool.ActiveCount + " m_expandedNodes.Count === " + m_expandedNodes.Count);
			}
			//System.Diagnostics.Debug.Assert(m_nodePool.ActiveCount == m_expandedNodes.Count);

			return newNode;
		}

		//将该节点设置为open并加入到openNodes列表中
		protected void OpenNode(PathNode node)
		{
			//System.Diagnostics.Debug.Assert(node.State != PathNode.eState.kOpen);
			node.State = PathNode.eState.kOpen;
			m_openNodes.Add(node);
		}

		//设置
		protected void CloseNode(PathNode node)
		{
			node.State = PathNode.eState.kClosed;
		}

        public Vector3 GetBeginPos()
        {
            return mBeginPos;
        }

        public Vector3 GetEndPos()
        {
            return mEndPos;
        }
    }
}
