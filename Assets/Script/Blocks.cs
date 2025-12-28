using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game
{
    public class Blocks : MonoBehaviour
    {
        [SerializeField] private Board board
            ;
        [SerializeField] private Block[] blocks;

        [Space(8.0f)]
        [SerializeField] private GameObject loseGameObject;

        private int[] polyominosIndexes;

        private int blockCount = 0 ;
        private void Start()
        {
        var horizontalPadding = 0.5f; 
        var gapCells = 1; 

        var cellSize = (Board.Size - 2.0f * horizontalPadding) / (blocks.Length * Block.Size + (blocks.Length - 1) * gapCells);
        var blockWidthWorld = Block.Size * cellSize;
        var gap = gapCells * cellSize;
        var totalWidth = blocks.Length * blockWidthWorld + (blocks.Length - 1) * gap;
        var startX = (Board.Size - totalWidth) * 0.5f + blockWidthWorld * 0.5f;

        var verticalPadding = 0.25f;
        var y = -verticalPadding - (blockWidthWorld * 0.5f);

        for (var i = 0; i < blocks.Length; ++i)
        {
            var x = startX + i * (blockWidthWorld + gap);
            blocks[i].transform.localPosition = new Vector3(x, y, 0.0f);
            blocks[i].transform.localScale = new Vector3(cellSize, cellSize, cellSize);
            blocks[i].Initialize();
        }
            polyominosIndexes = new int[blocks.Length];
            Generate();
        }
    
        private void Generate()
        {
            for (var i = 0; i < blocks.Length; i++)
            {
                polyominosIndexes[i] = Random.Range(0, Polyominos.Length);
                blocks[i].gameObject.SetActive(true);
                blocks[i].Show(polyominosIndexes[i]);

                ++blockCount;
            }
        }

        public void Remove()
        {
            --blockCount;
            if (blockCount <= 0)
            {
                blockCount = 0;
                Generate();
            }

            var lose = true;

            for (var i = 0; i < blocks.Length; i++)
            {
                if (blocks[i].gameObject.activeSelf == true && board.CheckPlace(polyominosIndexes[i]) == true)
                {
                    lose = false;
                    break;
                }
            }
            if (lose == true)
            {
                Lose();
            }
        }
        public void ResetBlocksSortingOrders()
        {
            for (var i = 0; i < blocks.Length; i++)
            {
                blocks[i].SetSortingOrder(0);
            }
        }

        private void Lose()
        {
            loseGameObject.SetActive(true);
            StartCoroutine(DelayAndLoseCoroutine());
        }
        private IEnumerator DelayAndLoseCoroutine()
        {
            yield return new WaitForSeconds(3.0f);
            SceneManager.LoadScene("Game");
        }
    }
}

