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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class SharedCNAMEInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>共享CNAME类型：取值范围如下：</p><li>custom：由用户创建的自定义共享CNAME</li><li>ip-ssl：IP SSL类型的共享CNAME</li><li>zero-rating：免流类型的共享CNAME</li><li>preset：预置资源类型的共享CNAME</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>共享CNAME名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SharedCNAME")]
        public string SharedCNAME{ get; set; }

        /// <summary>
        /// <p>描述。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>当type为ip-ssl时，展示该共享CNAME关联的 IP SSL 配置信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IPSSLConfig")]
        public IPSSLConfig IPSSLConfig{ get; set; }

        /// <summary>
        /// <p>共享CNAME绑定的加速域名数量。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindDomainCount")]
        public long? BindDomainCount{ get; set; }

        /// <summary>
        /// <p>加入该共享CNAME的加速域名列表。当加入的域名数量超过100个时，只返回前100个加速域名。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccelerationDomains")]
        public ReferenceHolder[] AccelerationDomains{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "SharedCNAME", this.SharedCNAME);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamObj(map, prefix + "IPSSLConfig.", this.IPSSLConfig);
            this.SetParamSimple(map, prefix + "BindDomainCount", this.BindDomainCount);
            this.SetParamArrayObj(map, prefix + "AccelerationDomains.", this.AccelerationDomains);
        }
    }
}

