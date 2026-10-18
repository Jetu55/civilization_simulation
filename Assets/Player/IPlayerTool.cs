public interface IPlayerTool
{
    void OnEnter();
    void OnHover(in GridInteractionContext context);
    void OnUse(in GridInteractionContext context);
    void OnCancel();
    void OnExit();
}