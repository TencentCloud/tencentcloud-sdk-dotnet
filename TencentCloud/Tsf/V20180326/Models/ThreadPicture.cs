/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Tsf.V20180326.Models
{
    using System.Collections.Generic;

    public class ThreadPicture : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 总线程数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThreadCount")]
        public CurvePoint[] ThreadCount{ get; set; }

        /// <summary>
        /// 活跃线程数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThreadActive")]
        public CurvePoint[] ThreadActive{ get; set; }

        /// <summary>
        /// 守护线程数 拼写错误，废弃
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeamonThreadCount")]
        [System.Obsolete]
        public CurvePoint[] DeamonThreadCount{ get; set; }

        /// <summary>
        /// 守护线程数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DaemonThreadCount")]
        public CurvePoint[] DaemonThreadCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "ThreadCount.", this.ThreadCount);
            this.SetParamArrayObj(map, prefix + "ThreadActive.", this.ThreadActive);
            this.SetParamArrayObj(map, prefix + "DeamonThreadCount.", this.DeamonThreadCount);
            this.SetParamArrayObj(map, prefix + "DaemonThreadCount.", this.DaemonThreadCount);
        }
    }
}

