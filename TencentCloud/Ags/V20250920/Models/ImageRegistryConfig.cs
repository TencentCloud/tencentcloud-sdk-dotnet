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

namespace TencentCloud.Ags.V20250920.Models
{
    using System.Collections.Generic;

    public class ImageRegistryConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>registry 凭证资源 ID，作为唯一 credential 字段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CredentialId")]
        public string CredentialId{ get; set; }

        /// <summary>
        /// <p>registry 只能通过用户 VPC 访问时传入</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkConfig")]
        public ImageRegistryNetworkConfig NetworkConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CredentialId", this.CredentialId);
            this.SetParamObj(map, prefix + "NetworkConfig.", this.NetworkConfig);
        }
    }
}

