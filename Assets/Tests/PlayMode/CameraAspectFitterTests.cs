using NUnit.Framework;
using UnityEngine;

public class CameraAspectFitterTests
{
    private GameObject CreateGridWithGameManager(int width, int height, float cellSize)
    {
        var go = new GameObject("TestGridManager");
        var grid = go.AddComponent<GridManager>();
        grid.width = width;
        grid.height = height;
        grid.cellSize = cellSize;
        go.AddComponent<GameManager>();

        return go;
    }

    private CameraAspectFitter CreateFitter()
    {
        var go = new GameObject("TestCamera", typeof(Camera), typeof(CameraAspectFitter));
        return go.GetComponent<CameraAspectFitter>();
    }

    [Test]
    public void Fit_WideScreen_FitsByHeight()
    {
        GameObject gridGO = CreateGridWithGameManager(10, 10, 1f);
        CameraAspectFitter fitter = CreateFitter();

        fitter.Fit(2f);

        Assert.AreEqual(6f, fitter.GetComponent<Camera>().orthographicSize, 0.001f);

        Object.DestroyImmediate(gridGO);
        Object.DestroyImmediate(fitter.gameObject);
    }

    [Test]
    public void Fit_NarrowScreen_FitsByWidth()
    {
        GameObject gridGO = CreateGridWithGameManager(10, 10, 1f);
        CameraAspectFitter fitter = CreateFitter();

        fitter.Fit(0.5f);

        Assert.AreEqual(12f, fitter.GetComponent<Camera>().orthographicSize, 0.001f);

        Object.DestroyImmediate(gridGO);
        Object.DestroyImmediate(fitter.gameObject);
    }

    [Test]
    public void Fit_SquareScreen_MatchesGridAspect()
    {
        GameObject gridGO = CreateGridWithGameManager(10, 10, 1f);
        CameraAspectFitter fitter = CreateFitter();

        fitter.Fit(1f);

        Assert.AreEqual(6f, fitter.GetComponent<Camera>().orthographicSize, 0.001f);

        Object.DestroyImmediate(gridGO);
        Object.DestroyImmediate(fitter.gameObject);
    }

    [Test]
    public void Fit_PositionsCameraAtGridCenter()
    {
        GameObject gridGO = CreateGridWithGameManager(10, 10, 1f);
        CameraAspectFitter fitter = CreateFitter();

        fitter.Fit(1f);

        Vector3 position = fitter.transform.position;
        Assert.AreEqual(5f, position.x, 0.001f);
        Assert.AreEqual(5f, position.y, 0.001f);

        Object.DestroyImmediate(gridGO);
        Object.DestroyImmediate(fitter.gameObject);
    }
}
