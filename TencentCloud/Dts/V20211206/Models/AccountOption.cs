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

    public class AccountOption : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>源端账号</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcAccount")]
        public string SrcAccount{ get; set; }

        /// <summary>
        /// <p>源端账号对应的权限</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcGrants")]
        public string SrcGrants{ get; set; }

        /// <summary>
        /// <p>目标端账号</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DstAccount")]
        public string DstAccount{ get; set; }

        /// <summary>
        /// <p>目标端账号对应的权限</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DstGrants")]
        public string DstGrants{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SrcAccount", this.SrcAccount);
            this.SetParamSimple(map, prefix + "SrcGrants", this.SrcGrants);
            this.SetParamSimple(map, prefix + "DstAccount", this.DstAccount);
            this.SetParamSimple(map, prefix + "DstGrants", this.DstGrants);
        }
    }
}

