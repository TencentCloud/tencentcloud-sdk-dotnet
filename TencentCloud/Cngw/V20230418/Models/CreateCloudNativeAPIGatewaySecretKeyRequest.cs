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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class CreateCloudNativeAPIGatewaySecretKeyRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>密钥生成方式。</p><p>枚举值：</p><ul><li>System：系统自动生成</li><li>Custom：用户自定义（需传 SecretValue）</li><li>KMS：使用 KMS 密钥（需传 KmsKeyName 与 KmsKeyVersion）</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GenerateType")]
        public string GenerateType{ get; set; }

        /// <summary>
        /// <p>密钥名称，2-60 字符。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>密钥归属资源类型。</p><p>枚举值：</p><ul><li>Consumer：消费者</li><li>ModelService：模型服务</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// <p>密钥协议类型。</p><p>枚举值：</p><ul><li>ApiKey</li><li>Basic</li><li>Hmac</li><li>OAuth2</li><li>JWT</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretType")]
        public string SecretType{ get; set; }

        /// <summary>
        /// <p>密钥描述。最长 200 字符。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>JWT凭证配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JWTCredentialConfig")]
        public AIGWJWTCredentialConfig JWTCredentialConfig{ get; set; }

        /// <summary>
        /// <p>KMS 密钥名称。GenerateType=KMS 时必填。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KmsKeyName")]
        public string KmsKeyName{ get; set; }

        /// <summary>
        /// <p>KMS 密钥版本。GenerateType=KMS 时必填。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KmsKeyVersion")]
        public string KmsKeyVersion{ get; set; }

        /// <summary>
        /// <p>OAuth2.0凭证配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OAuthCredentialConfig")]
        public AIGWOAuthCredentialConfig OAuthCredentialConfig{ get; set; }

        /// <summary>
        /// <p>OIDC凭证配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OIDCCredentialConfig")]
        public AIGWOIDCCredentialConfig OIDCCredentialConfig{ get; set; }

        /// <summary>
        /// <p>第三方平台类型</p><p>枚举值：</p><ul><li>Dify： Dify平台</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Provider")]
        public string Provider{ get; set; }

        /// <summary>
        /// <p>密钥值，长度 8-256。GenerateType=Custom 时必填。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretValue")]
        public string SecretValue{ get; set; }

        /// <summary>
        /// <p>AK/SK凭证配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AKSKCredentialConfig")]
        public AIGWAKSKCredentialConfig AKSKCredentialConfig{ get; set; }

        /// <summary>
        /// <p>CAM凭证配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CAMCredentialConfig")]
        public AIGWCAMCredentialConfig CAMCredentialConfig{ get; set; }

        /// <summary>
        /// <p>Bearer Token凭证配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BearerTokenCredentialConfig")]
        public AIGWBearerTokenCredentialConfig BearerTokenCredentialConfig{ get; set; }

        /// <summary>
        /// <p>自定义Header凭证配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomHeaderCredentialConfig")]
        public AIGWCustomHeaderCredentialConfig CustomHeaderCredentialConfig{ get; set; }

        /// <summary>
        /// <p>自定义Query参数凭证配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryParamCredentialConfig")]
        public AIGWQueryParamCredentialConfig QueryParamCredentialConfig{ get; set; }

        /// <summary>
        /// <p>Basic Auth凭证配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BasicCredentialConfig")]
        public AIGWBasicCredentialConfig BasicCredentialConfig{ get; set; }

        /// <summary>
        /// <p>消费者私有 API Key 有效期配置，仅网关版本 &gt;= 3.9.9 支持。省略时默认 90 天、Asia/Shanghai（可受服务端策略限制）；旧版本省略仍为永久，显式传入则拒绝。不可为 null；不接受客户端过期时间戳。 仅 ResourceType=Consumer 且 SecretType=ApiKey 可配置；KMS 有限期受服务端同步能力限制。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Validity")]
        public APIKeyValidity Validity{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "GenerateType", this.GenerateType);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "SecretType", this.SecretType);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamObj(map, prefix + "JWTCredentialConfig.", this.JWTCredentialConfig);
            this.SetParamSimple(map, prefix + "KmsKeyName", this.KmsKeyName);
            this.SetParamSimple(map, prefix + "KmsKeyVersion", this.KmsKeyVersion);
            this.SetParamObj(map, prefix + "OAuthCredentialConfig.", this.OAuthCredentialConfig);
            this.SetParamObj(map, prefix + "OIDCCredentialConfig.", this.OIDCCredentialConfig);
            this.SetParamSimple(map, prefix + "Provider", this.Provider);
            this.SetParamSimple(map, prefix + "SecretValue", this.SecretValue);
            this.SetParamObj(map, prefix + "AKSKCredentialConfig.", this.AKSKCredentialConfig);
            this.SetParamObj(map, prefix + "CAMCredentialConfig.", this.CAMCredentialConfig);
            this.SetParamObj(map, prefix + "BearerTokenCredentialConfig.", this.BearerTokenCredentialConfig);
            this.SetParamObj(map, prefix + "CustomHeaderCredentialConfig.", this.CustomHeaderCredentialConfig);
            this.SetParamObj(map, prefix + "QueryParamCredentialConfig.", this.QueryParamCredentialConfig);
            this.SetParamObj(map, prefix + "BasicCredentialConfig.", this.BasicCredentialConfig);
            this.SetParamObj(map, prefix + "Validity.", this.Validity);
        }
    }
}

