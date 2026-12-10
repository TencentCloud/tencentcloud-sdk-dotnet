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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class ServiceCallInfoV2 : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 服务组id
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceGroupId")]
        public string ServiceGroupId{ get; set; }

        /// <summary>
        /// 服务的公网调用地址
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InternetEndpoint")]
        public string InternetEndpoint{ get; set; }

        /// <summary>
        /// 鉴权是否开启
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizationEnable")]
        public bool? AuthorizationEnable{ get; set; }

        /// <summary>
        /// 鉴权token，仅当AuthorizationEnable为true时有效
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthToken")]
        public string AuthToken{ get; set; }

        /// <summary>
        /// LLM token 列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthTokens")]
        public AuthToken[] AuthTokens{ get; set; }

        /// <summary>
        /// 是否开启限流
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableLimit")]
        public bool? EnableLimit{ get; set; }

        /// <summary>
        /// 访问grpc时需携带的虚拟Host
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GrpcHost")]
        public string GrpcHost{ get; set; }

        /// <summary>
        /// 网关相关配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayConfig")]
        public GatewayConfig GatewayConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServiceGroupId", this.ServiceGroupId);
            this.SetParamSimple(map, prefix + "InternetEndpoint", this.InternetEndpoint);
            this.SetParamSimple(map, prefix + "AuthorizationEnable", this.AuthorizationEnable);
            this.SetParamSimple(map, prefix + "AuthToken", this.AuthToken);
            this.SetParamArrayObj(map, prefix + "AuthTokens.", this.AuthTokens);
            this.SetParamSimple(map, prefix + "EnableLimit", this.EnableLimit);
            this.SetParamSimple(map, prefix + "GrpcHost", this.GrpcHost);
            this.SetParamObj(map, prefix + "GatewayConfig.", this.GatewayConfig);
        }
    }
}

