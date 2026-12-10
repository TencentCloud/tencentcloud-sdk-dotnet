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

namespace TencentCloud.Cloudapp.V20220530.Models
{
    using System.Collections.Generic;

    public class ResourcePackLicense : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>licenseID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicenseId")]
        public string LicenseId{ get; set; }

        /// <summary>
        /// <p>激活时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActivationDate")]
        public string ActivationDate{ get; set; }

        /// <summary>
        /// <p>过期时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpirationDate")]
        public string ExpirationDate{ get; set; }

        /// <summary>
        /// <p>license状态</p><p>枚举值：</p><ul><li>Active： 已激活</li><li>Expired： 已过期</li><li>Isolated： 已隔离</li><li>Destroyed： 已销毁</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>license规格</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizedSpecification")]
        public SaleParam[] AuthorizedSpecification{ get; set; }

        /// <summary>
        /// <p>资源ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LicenseId", this.LicenseId);
            this.SetParamSimple(map, prefix + "ActivationDate", this.ActivationDate);
            this.SetParamSimple(map, prefix + "ExpirationDate", this.ExpirationDate);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArrayObj(map, prefix + "AuthorizedSpecification.", this.AuthorizedSpecification);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
        }
    }
}

