using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class CubeGenerator : MonoBehaviour
{
    void Start()
    {
        Mesh mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;

        // 1. Khai báo tọa độ 8 đỉnh (Vertices)
        Vector3[] vertices = new Vector3[]
        {
            new Vector3(0, 0, 0), // Đỉnh 0: Dưới-Trái-Trước
            new Vector3(1, 0, 0), // Đỉnh 1: Dưới-Phải-Trước
            new Vector3(1, 1, 0), // Đỉnh 2: Trên-Phải-Trước
            new Vector3(0, 1, 0), // Đỉnh 3: Trên-Trái-Trước
            new Vector3(0, 1, 1), // Đỉnh 4: Trên-Trái-Sau
            new Vector3(1, 1, 1), // Đỉnh 5: Trên-Phải-Sau
            new Vector3(1, 0, 1), // Đỉnh 6: Dưới-Phải-Sau
            new Vector3(0, 0, 1)  // Đỉnh 7: Dưới-Trái-Sau
        };

        // 2. Định nghĩa các tam giác (Triangles)
        int[] triangles = new int[]
        {
            // Mặt trước (Nối đỉnh 0-2-1 và 0-3-2)
            0, 2, 1,
            0, 3, 2,

            // Mặt trên
            3, 4, 2,
            4, 5, 2,

            // Mặt sau
            5, 4, 7,
            5, 7, 6,

            // Mặt dưới
            0, 6, 7,
            0, 1, 6,

            // Mặt trái
            0, 7, 4,
            0, 4, 3,

            // Mặt phải
            1, 2, 5,
            1, 5, 6
        };

        // 3. Gán dữ liệu vào Mesh
        mesh.vertices = vertices;
        mesh.triangles = triangles;

        // Tính toán lại pháp tuyến (Normals) để khối nhận ánh sáng chuẩn xác
        mesh.RecalculateNormals();
    }
}