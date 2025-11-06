namespace KW.FaceAuth.Models
{
    internal static class Url
    {
        internal static string RecognitionApiUrl = "{0}/recognition/recognize?limit={1}&det_prob_threshold={2}&face_plugins=age%2Cgender%27";
        internal static string FaceSubjectApiUrl = "{0}/recognition/faces?subject={1}&det_prob_threshold={2}";
    }
}
