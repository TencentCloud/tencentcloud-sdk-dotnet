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

namespace TencentCloud.Dataagent.V20250513.Models
{
    using System.Collections.Generic;

    public class QueryChunkListResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>总数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Total")]
        public long? Total{ get; set; }

        /// <summary>
        /// <p>文档的自动分段数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoTotal")]
        public long? AutoTotal{ get; set; }

        /// <summary>
        /// <p>文档的手动新建分段数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ManualTotal")]
        public long? ManualTotal{ get; set; }

        /// <summary>
        /// <p>分片信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Chunks")]
        public Chunk[] Chunks{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Total", this.Total);
            this.SetParamSimple(map, prefix + "AutoTotal", this.AutoTotal);
            this.SetParamSimple(map, prefix + "ManualTotal", this.ManualTotal);
            this.SetParamArrayObj(map, prefix + "Chunks.", this.Chunks);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

