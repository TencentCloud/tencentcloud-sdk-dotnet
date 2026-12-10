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

namespace TencentCloud.Organization.V20210331.Models
{
    using System.Collections.Generic;

    public class UpdateSCIMCredentialStatusRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 空间ID。z-前缀开头，后面是12位随机数字/小写字母
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// SCIM密钥ID。scimcred-前缀开头，后面是12位随机数字/小写字母。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CredentialId")]
        public string CredentialId{ get; set; }

        /// <summary>
        /// SCIM密钥状态。Enabled：启用。 Disabled：禁用。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewStatus")]
        public string NewStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "CredentialId", this.CredentialId);
            this.SetParamSimple(map, prefix + "NewStatus", this.NewStatus);
        }
    }
}

