namespace StressSystem
{
    /// <summary>
    /// Interface for objects that can receive stress input, typically used to trigger camera shake or other stress-related effects.
    /// </summary>
    public interface IStressReceiver
    {
        /// <summary>
        /// Induces stress on the receiver, which can be used to trigger camera shake or other effects.
        /// </summary>
        /// <param name="stress">[0,1] Amount of stress to apply to the object</param>
        public void InduceStress(float stress);
    }
}