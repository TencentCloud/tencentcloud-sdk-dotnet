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

namespace TencentCloud.Cam.V20190116.Models
{
    using System.Collections.Generic;

    public class DescribeUserSAMLConfigResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>SAML元数据文档</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SAMLMetadata")]
        public string SAMLMetadata{ get; set; }

        /// <summary>
        /// <p>状态：0:未设置，11:已开启，2:已禁用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// <p>辅助域名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuxiliaryDomain")]
        public string AuxiliaryDomain{ get; set; }

        /// <summary>
        /// <p>SAML身份提供商的 X.509 证书概要信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Certificates")]
        public IdPMetadataCertificate[] Certificates{ get; set; }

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
            this.SetParamSimple(map, prefix + "SAMLMetadata", this.SAMLMetadata);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "AuxiliaryDomain", this.AuxiliaryDomain);
            this.SetParamArrayObj(map, prefix + "Certificates.", this.Certificates);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

