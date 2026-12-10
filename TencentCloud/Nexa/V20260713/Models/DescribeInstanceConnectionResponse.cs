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

namespace TencentCloud.Nexa.V20260713.Models
{
    using System.Collections.Generic;

    public class DescribeInstanceConnectionResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Nexa 引擎连接端点。Nexa 引擎按固定顺序返回 4 个连接端点。默认连接端点随实例创建开通；其余端点默认未开启，状态（Status）为 closed，连接地址（Address）为空。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nexa")]
        public ConnectionEndpoint[] Nexa{ get; set; }

        /// <summary>
        /// <p>Search 引擎连接端点列表</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Search")]
        public ConnectionEndpoint[] Search{ get; set; }

        /// <summary>
        /// <p>Analysis 引擎连接端点列表</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Analysis")]
        public ConnectionEndpoint[] Analysis{ get; set; }

        /// <summary>
        /// <p>宽表引擎 连接端点。宽表引擎未启用或尚未建成时，返回空数组。连接开通中会返回一个端点，但连接地址（Address）为空；连接开通后，该端点会提供用于读写宽表数据的连接地址。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WideTable")]
        public ConnectionEndpoint[] WideTable{ get; set; }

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
            this.SetParamArrayObj(map, prefix + "Nexa.", this.Nexa);
            this.SetParamArrayObj(map, prefix + "Search.", this.Search);
            this.SetParamArrayObj(map, prefix + "Analysis.", this.Analysis);
            this.SetParamArrayObj(map, prefix + "WideTable.", this.WideTable);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

