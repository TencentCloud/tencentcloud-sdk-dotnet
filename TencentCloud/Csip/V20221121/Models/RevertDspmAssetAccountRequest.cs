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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class RevertDspmAssetAccountRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetId")]
        public string AssetId{ get; set; }

        /// <summary>
        /// 账号名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Account")]
        public string Account{ get; set; }

        /// <summary>
        /// 主机地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Host")]
        public string Host{ get; set; }

        /// <summary>
        /// 是否回退权限
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivilegeFlag")]
        public long? PrivilegeFlag{ get; set; }

        /// <summary>
        /// 是否回退密码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PasswordFlag")]
        public long? PasswordFlag{ get; set; }

        /// <summary>
        /// 风险id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskId")]
        public string RiskId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AssetId", this.AssetId);
            this.SetParamSimple(map, prefix + "Account", this.Account);
            this.SetParamSimple(map, prefix + "Host", this.Host);
            this.SetParamSimple(map, prefix + "PrivilegeFlag", this.PrivilegeFlag);
            this.SetParamSimple(map, prefix + "PasswordFlag", this.PasswordFlag);
            this.SetParamSimple(map, prefix + "RiskId", this.RiskId);
        }
    }
}

