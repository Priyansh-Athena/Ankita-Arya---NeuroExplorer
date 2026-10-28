namespace NeuroExplorer
{
    internal static class LessonContent
    {
        public static readonly string[] Modules = { "Parkinson's", "Alzheimer's", "ALS", "Huntington's", "Schizophrenia", "Depression", "Anxiety disorders", "Bipolar disorder", "Dissociative identity disorder" };
        public static readonly string[] Tabs = { "Overview", "Biology", "Daily life", "Care & support", "Quiz", "Sources" };
        public static readonly string[] Copy = {
            "Parkinson's affects movement and many other functions. Experiences and progression differ between people.\n\nIn this lesson, explore a schematic brain, follow a simplified dopamine pathway, and connect biological changes to everyday activities.\n\nLearning goals\n1. Locate the substantia nigra in this conceptual model.\n2. Explain dopamine's role in movement circuits.\n3. Recognize movement and non-movement symptoms.",
            "Some dopamine-producing nerve cells in the substantia nigra become impaired or are lost. This changes signaling in circuits involving the basal ganglia that help regulate movement.\n\nSelect the colored structures, hide a hemisphere, or isolate the pathway.\n\nCompare the two signaling illustrations. Particle density is a teaching device: it is not a measurement of dopamine, disease severity, or an individual person's brain. Parkinson's involves more than this one pathway.",
            "Slower movement and stiffness can make dressing, writing, or getting up from a chair more difficult. A resting tremor can occur, but not everyone has one. Balance and walking can also change.\n\nSleep difficulties, constipation, changes in mood, and thinking difficulties may occur. Symptoms vary considerably.\n\nA useful response is to allow extra time, ask what assistance is wanted, and adapt the task. This model illustrates a pathway; it does not reproduce the experience of living with Parkinson's.",
            "Care is tailored to each person. Medicines such as levodopa can improve movement symptoms. Physiotherapy, occupational therapy, speech therapy, exercise, and practical support can help daily functioning.\n\nSome people may benefit from surgery such as deep brain stimulation after specialist assessment. These approaches do not cure Parkinson's.\n\nThis prototype provides general education, not diagnosis or treatment instructions. Medical content still requires clinical review before public release."
        };
        public static readonly string[] Questions = {
            "Which chemical messenger is central to the pathway illustrated here?",
            "Which statement about symptoms is accurate?",
            "What can care and support achieve?"
        };
        public static readonly string[][] Answers = {
            new[] { "Dopamine", "Insulin", "Hemoglobin" },
            new[] { "Everyone has identical symptoms", "Symptoms can involve movement, sleep, and mood", "Tremor is always present" },
            new[] { "Always cure Parkinson's", "Replace every need for specialist care", "Help manage symptoms and daily functioning" }
        };
        public static readonly string[] Feedback = {
            "Dopamine helps regulate activity in movement circuits. The full biology is more complex than this diagram.",
            "Symptoms vary and can include movement and non-movement changes. Tremor is not universal.",
            "Individualized treatment and rehabilitation can help; there is currently no cure."
        };
    }
}

