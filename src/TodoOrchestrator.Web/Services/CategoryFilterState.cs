namespace TodoOrchestrator.Web.Services;

public class CategoryFilterState
{
    public int SelectedCategoryId { get; private set; }

    public event Action? Changed;

    public void SetSelected(int categoryId)
    {
        SelectedCategoryId = categoryId;
        Changed?.Invoke();
    }

    public void NotifyChanged() => Changed?.Invoke();
}
