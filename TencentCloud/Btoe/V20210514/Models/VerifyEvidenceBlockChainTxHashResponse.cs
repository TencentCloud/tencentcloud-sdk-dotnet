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

namespace TencentCloud.Btoe.V20210514.Models
{
    using System.Collections.Generic;

    public class VerifyEvidenceBlockChainTxHashResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 核验结果，true为核验成功，fals为核验失败
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Result")]
        public bool? Result{ get; set; }

        /// <summary>
        /// 存证时间，仅当核验结果为true时返回
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvidenceTime")]
        public string EvidenceTime{ get; set; }

        /// <summary>
        /// 存证编码，仅当核验结果为true时返回
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvidenceId")]
        public string EvidenceId{ get; set; }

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
            this.SetParamSimple(map, prefix + "Result", this.Result);
            this.SetParamSimple(map, prefix + "EvidenceTime", this.EvidenceTime);
            this.SetParamSimple(map, prefix + "EvidenceId", this.EvidenceId);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

