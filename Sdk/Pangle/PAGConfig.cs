


namespace ByteDance.Pangle
{
    public sealed class PAGConfig
    {
        internal string appId;// 应用ID
        internal bool debugLog;//测试阶段打开，可以通过日志排查问题，上线时去除该调用
        internal bool supportMultiProcess;//是否支持多进程
        internal string data; // jsonArr格式的字符串，透传数据
        internal int titleBarTheme = 0;///落地页主题： 0:亮色主题, 1:暗色主题, -1:无title bar

        public class Builder
        {
            private PAGConfig config = new PAGConfig();

            public Builder SetAppId(string appId)
            {
                this.config.appId = appId;
                return this;
            }

            public Builder SetDebugLog(bool debugLog)
            {
                this.config.debugLog = debugLog;
                return this;
            }

            public Builder SetSupportMultiProcesse(bool supportMultiProcess)
            {
                this.config.supportMultiProcess = supportMultiProcess;
                return this;
            }

            public Builder SetData(string data)
            {
                this.config.data = data;
                return this;
            }

            public Builder SetTitleBarTheme(int titleBarTheme)
            {
                this.config.titleBarTheme = titleBarTheme;
                return this;
            }

            public PAGConfig Build()
            {
                return this.config;
            }
        }
    }
}

