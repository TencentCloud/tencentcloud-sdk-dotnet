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

namespace TencentCloud.Dts.V20211206.Models
{
    using System.Collections.Generic;

    public class ModifySyncRateLimitRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>同步任务ID，可通过<a href="https://cloud.tencent.com/document/product/571/82103">DescribeSyncJobs</a>接口获取。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobId")]
        public string JobId{ get; set; }

        /// <summary>
        /// <p>同步任务全量导出线程数、有效值为 1-16</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DumpThread")]
        public long? DumpThread{ get; set; }

        /// <summary>
        /// <p>同步任务全量导出的 Rps 限制、需要大于 0;对于mongodb最大值为20000，其他数据库最大值为50000000</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DumpRps")]
        public long? DumpRps{ get; set; }

        /// <summary>
        /// <p>同步任务全量导入线程数、有效值为 1-16</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadThread")]
        public long? LoadThread{ get; set; }

        /// <summary>
        /// <p>同步任务增量导入线程数、有效值为 1-128</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SinkerThread")]
        public long? SinkerThread{ get; set; }

        /// <summary>
        /// <p>同步任务全量导入的Rps</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadRps")]
        public long? LoadRps{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "JobId", this.JobId);
            this.SetParamSimple(map, prefix + "DumpThread", this.DumpThread);
            this.SetParamSimple(map, prefix + "DumpRps", this.DumpRps);
            this.SetParamSimple(map, prefix + "LoadThread", this.LoadThread);
            this.SetParamSimple(map, prefix + "SinkerThread", this.SinkerThread);
            this.SetParamSimple(map, prefix + "LoadRps", this.LoadRps);
        }
    }
}

