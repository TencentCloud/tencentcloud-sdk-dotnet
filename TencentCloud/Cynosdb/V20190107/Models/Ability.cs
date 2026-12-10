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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class Ability : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>是否支持从可用区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportSlaveZone")]
        public string IsSupportSlaveZone{ get; set; }

        /// <summary>
        /// <p>不支持从可用区的原因</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NonsupportSlaveZoneReason")]
        public string NonsupportSlaveZoneReason{ get; set; }

        /// <summary>
        /// <p>是否支持RO实例</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportRo")]
        public string IsSupportRo{ get; set; }

        /// <summary>
        /// <p>不支持RO实例的原因</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NonsupportRoReason")]
        public string NonsupportRoReason{ get; set; }

        /// <summary>
        /// <p>是否支持手动发起快照备份</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportManualSnapshot")]
        public string IsSupportManualSnapshot{ get; set; }

        /// <summary>
        /// <p>是否支持透明数据加密</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportTransparentDataEncryption")]
        public string IsSupportTransparentDataEncryption{ get; set; }

        /// <summary>
        /// <p>不支持透明数据加密原因</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoSupportTransparentDataEncryptionReason")]
        public string NoSupportTransparentDataEncryptionReason{ get; set; }

        /// <summary>
        /// <p>是否支持手动发起逻辑备份</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportManualLogic")]
        public string IsSupportManualLogic{ get; set; }

        /// <summary>
        /// <p>是否支持开启全局加密</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportGlobalEncryption")]
        public string IsSupportGlobalEncryption{ get; set; }

        /// <summary>
        /// <p>不支持全局加密的原因</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoSupportGlobalEncryptionReason")]
        public string NoSupportGlobalEncryptionReason{ get; set; }

        /// <summary>
        /// <p>不支持透明加密原因状态码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoSupportTransparentDataEncryptionReasonCode")]
        public string NoSupportTransparentDataEncryptionReasonCode{ get; set; }

        /// <summary>
        /// <p>不支持全局加密原因状态码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoSupportGlobalEncryptionReasonCode")]
        public string NoSupportGlobalEncryptionReasonCode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "IsSupportSlaveZone", this.IsSupportSlaveZone);
            this.SetParamSimple(map, prefix + "NonsupportSlaveZoneReason", this.NonsupportSlaveZoneReason);
            this.SetParamSimple(map, prefix + "IsSupportRo", this.IsSupportRo);
            this.SetParamSimple(map, prefix + "NonsupportRoReason", this.NonsupportRoReason);
            this.SetParamSimple(map, prefix + "IsSupportManualSnapshot", this.IsSupportManualSnapshot);
            this.SetParamSimple(map, prefix + "IsSupportTransparentDataEncryption", this.IsSupportTransparentDataEncryption);
            this.SetParamSimple(map, prefix + "NoSupportTransparentDataEncryptionReason", this.NoSupportTransparentDataEncryptionReason);
            this.SetParamSimple(map, prefix + "IsSupportManualLogic", this.IsSupportManualLogic);
            this.SetParamSimple(map, prefix + "IsSupportGlobalEncryption", this.IsSupportGlobalEncryption);
            this.SetParamSimple(map, prefix + "NoSupportGlobalEncryptionReason", this.NoSupportGlobalEncryptionReason);
            this.SetParamSimple(map, prefix + "NoSupportTransparentDataEncryptionReasonCode", this.NoSupportTransparentDataEncryptionReasonCode);
            this.SetParamSimple(map, prefix + "NoSupportGlobalEncryptionReasonCode", this.NoSupportGlobalEncryptionReasonCode);
        }
    }
}

