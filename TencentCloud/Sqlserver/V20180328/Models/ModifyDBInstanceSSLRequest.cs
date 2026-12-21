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

namespace TencentCloud.Sqlserver.V20180328.Models
{
    using System.Collections.Generic;

    public class ModifyDBInstanceSSLRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>操作类型。enable-开启SSL，disable-关闭SSL，renew-更新证书有效期</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>操作设置。0-立即执行，1- 维护时间内执行，默认取值0。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WaitSwitch")]
        public ulong? WaitSwitch{ get; set; }

        /// <summary>
        /// <p>是否被KMS加密保护，0-表示否，1表示被KMS保护，默认取值0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsKMS")]
        public long? IsKMS{ get; set; }

        /// <summary>
        /// <p>IsKMS为1时必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyId")]
        public string KeyId{ get; set; }

        /// <summary>
        /// <p>IsKMS为1时必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyRegion")]
        public string KeyRegion{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "WaitSwitch", this.WaitSwitch);
            this.SetParamSimple(map, prefix + "IsKMS", this.IsKMS);
            this.SetParamSimple(map, prefix + "KeyId", this.KeyId);
            this.SetParamSimple(map, prefix + "KeyRegion", this.KeyRegion);
        }
    }
}

