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

namespace TencentCloud.Workbuddyenterprise.V20260709.Models
{
    using System.Collections.Generic;

    public class CreateAgentMemoryImportResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>导入 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImportId")]
        public string ImportId{ get; set; }

        /// <summary>
        /// <p>回显</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scope")]
        public string Scope{ get; set; }

        /// <summary>
        /// <p>受理状态：全部段已提交为 RUNNING；只提交了一部分为 PARTIAL_FAILED；一段都没提交上为 FAILED</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>切分后的总段数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SegmentCount")]
        public long? SegmentCount{ get; set; }

        /// <summary>
        /// <p>已提交给平台的段数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubmittedCount")]
        public long? SubmittedCount{ get; set; }

        /// <summary>
        /// <p>创建时间（RFC3339，UTC）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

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
            this.SetParamSimple(map, prefix + "ImportId", this.ImportId);
            this.SetParamSimple(map, prefix + "Scope", this.Scope);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "SegmentCount", this.SegmentCount);
            this.SetParamSimple(map, prefix + "SubmittedCount", this.SubmittedCount);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

