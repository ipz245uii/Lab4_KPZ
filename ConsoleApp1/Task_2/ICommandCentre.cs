public interface ICommandCentre
{
    bool RequestLanding(Aircraft aircraft);
    void NotifyTakeOff(Aircraft aircraft);
}