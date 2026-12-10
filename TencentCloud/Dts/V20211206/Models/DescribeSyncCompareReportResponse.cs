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

    public class DescribeSyncCompareReportResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>一致性校验摘要信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Abstract")]
        public CompareAbstractInfo Abstract{ get; set; }

        /// <summary>
        /// <p>一致性校验详细信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Detail")]
        public CompareDetailInfo Detail{ get; set; }

        /// <summary>
        /// <p>增量校验阶段的摘要</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IncAbstract")]
        public IncCompareAbstractInfo IncAbstract{ get; set; }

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
            this.SetParamObj(map, prefix + "Abstract.", this.Abstract);
            this.SetParamObj(map, prefix + "Detail.", this.Detail);
            this.SetParamObj(map, prefix + "IncAbstract.", this.IncAbstract);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

