using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MyNamespace
{
    public class TestScrollView : MonoBehaviour
    {
        [SerializeField] private GameObject m_prefab;
        [SerializeField] private ScrollRect m_scrollRect;
        [SerializeField] private GridLayoutGroup m_gridLayoutGroup;
        //垂直条
        [SerializeField] private Scrollbar m_scrollbar;

        //显示区一行最大列数
        [SerializeField] private int m_MaxViewColumnNum;
        //显示区一列最大行数
        [SerializeField] private int m_MaxViewRowNum;
        //内容区一列最大行数
        [SerializeField] private int m_MaxContentRowNum;
        //内容区最大高度
        [SerializeField] private float m_MaxContentHeigh;
        //内容物体大小
        [SerializeField] private Vector2 m_ItemSize = Vector2.zero;
        //内容物体列表
        [SerializeField] private List<GameObject> m_objLst = new();
        //内容物体数据列表
        [SerializeField] private List<object> m_dataLst = new();

        [SerializeField] private int m_rowIdx;

        private void Start()
        {
            m_scrollRect = GetComponent<ScrollRect>();
            m_gridLayoutGroup = m_scrollRect.content.GetComponent<GridLayoutGroup>();
            m_scrollRect.onValueChanged.AddListener(OnScrollRectScrollBarValueChanged);
            //m_scrollbar = m_scrollRect.verticalScrollbar;
            m_scrollbar = m_scrollRect.GetComponentInChildren<Scrollbar>();

            m_ItemSize.x = m_gridLayoutGroup.cellSize.x + m_gridLayoutGroup.spacing.x;
            m_ItemSize.y = m_gridLayoutGroup.cellSize.y + m_gridLayoutGroup.spacing.y;

            m_MaxViewColumnNum = Mathf.CeilToInt(m_scrollRect.viewport.sizeDelta.x / m_ItemSize.x);
            m_MaxViewRowNum = Mathf.CeilToInt(m_scrollRect.viewport.sizeDelta.y / m_ItemSize.y);
            m_MaxContentRowNum = m_MaxViewRowNum + 3;
            m_MaxContentHeigh = m_ItemSize.y * m_MaxContentRowNum;
            m_rowIdx = 0;

            m_scrollRect.content.sizeDelta = new Vector2(m_scrollRect.content.sizeDelta.x, m_MaxContentHeigh);
            ResetScrollBar2Zore();
        }

        private void CalcIdx()
        {
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
                Add();

            }
            if (Input.GetKeyDown(KeyCode.D))
            {
                Del();
            }
        }

        private void OnScrollRectScrollBarValueChanged(Vector2 v2)
        {
            Debug.Log($"scrollbaiValueChanged={v2}");

        }

        private void OnValidate()
        {
            if (m_scrollRect != null)
            {
                Debug.Log($"数量={m_scrollRect.content.childCount}");
                ResetScrollBar2Zore();
            }

        }

        private void ResetScrollBar2Zore()
        {
            if (m_objLst.Count > m_MaxViewRowNum * m_MaxViewRowNum)
            {
                m_scrollbar.size = m_MaxViewRowNum / (m_objLst.Count / m_MaxViewColumnNum);
                m_scrollbar.value = 0.0f;
            }
            else
            {
                m_scrollbar.size = 1.0f;
                m_scrollbar.value = 0.0f;
            }
        }

        private void Add()
        {
            GameObject go = Instantiate(m_prefab, m_scrollRect.content);
            m_objLst.Add(go);

            ResetScrollBar2Zore();
        }

        private void Del()
        {
            if (m_objLst.Count > 0)
            {
                var obj = m_objLst[m_objLst.Count - 1];
                m_objLst.RemoveAt(m_objLst.Count - 1);
                DestroyImmediate(obj);

                ResetScrollBar2Zore();
            }
        }


    }

}