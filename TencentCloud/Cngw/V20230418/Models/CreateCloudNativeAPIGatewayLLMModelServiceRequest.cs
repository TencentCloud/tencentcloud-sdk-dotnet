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

    public class CreateCloudNativeAPIGatewayLLMModelServiceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>网关 id。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>服务名称，最长60个字符，支持中英文大小写、数字及分隔符（“-”、“_”)，不能以数字和分隔符开头，不能以分隔符结尾。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>服务类型。目前仅支持 LLMService。枚举值：LLMService： 大语言模型服务</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceType")]
        public string ServiceType{ get; set; }

        /// <summary>
        /// <p>选择模型提供商, 选项：OpenAI、Anthropic、Azure OpenAI等。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelProvider")]
        public string ModelProvider{ get; set; }

        /// <summary>
        /// <p>API协议标准，根据供应商动态变化：OpenAI→OpenAI/v1，Anthropic→Anthropic/v1等</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelProtocol")]
        public string ModelProtocol{ get; set; }

        /// <summary>
        /// <p>模型选择方式，选项：Specify（指定模型）、PassThrough（透传请求模型）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelSelector")]
        public string ModelSelector{ get; set; }

        /// <summary>
        /// <p>LLM 厂商颁发的认证信息 token 。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretKeyIds")]
        public string[] SecretKeyIds{ get; set; }

        /// <summary>
        /// <p>默认模型，模型选择方式为 Specify 时必填。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultModel")]
        public string DefaultModel{ get; set; }

        /// <summary>
        /// <p>开启模型降级，模型选择方式为 Specify 时必填。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableModelFallback")]
        public bool? EnableModelFallback{ get; set; }

        /// <summary>
        /// <p>可以配置备用模型规则，EnableSpecifyModelFallbackxa0为 true 时必填。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelFallbackRule")]
        public CloudNativeAPIGatewayLLMModelFallbackRule ModelFallbackRule{ get; set; }

        /// <summary>
        /// <p>开启模型参数校验，是否校验客户端传递的 model 参数,xa0模型选择方式为 PassThrough 时必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableModelParamCheck")]
        public bool? EnableModelParamCheck{ get; set; }

        /// <summary>
        /// <p>模型检验信息，EnableModelParamCheckxa0为 true 时必填。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelParamCheckRule")]
        public CloudNativeAPIGatewayLLMModelParamCheckInfo ModelParamCheckRule{ get; set; }

        /// <summary>
        /// <p>描述。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>服务提供商自定义 url</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamURL")]
        public string UpstreamURL{ get; set; }

        /// <summary>
        /// <p>连接超时时间取值范围：[1, 3600000]单位：毫秒默认值：10000</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectTimeout")]
        public long? ConnectTimeout{ get; set; }

        /// <summary>
        /// <p>写入超时时间取值范围：[1, 3600000]单位：毫秒默认值：60000</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WriteTimeout")]
        public long? WriteTimeout{ get; set; }

        /// <summary>
        /// <p>读取超时时间取值范围：[1, 3600000]单位：毫秒默认值：60000</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadTimeout")]
        public long? ReadTimeout{ get; set; }

        /// <summary>
        /// <p>重试次数取值范围：[0, 5]单位：次默认值：0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Retries")]
        public long? Retries{ get; set; }

        /// <summary>
        /// <p>路径拼接模式枚举值：FixedPath： 固定地址AutoConcat： 自动拼接</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamUrlMode")]
        public string UpstreamUrlMode{ get; set; }

        /// <summary>
        /// <p>sni</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SNI")]
        public string SNI{ get; set; }

        /// <summary>
        /// <p>模型服务级别的配额上限（RPM/TPM）。需要网关版本 ≥ 3.9.4。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaLimit")]
        public AIGWLLMQuotaLimit QuotaLimit{ get; set; }

        /// <summary>
        /// <p>标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public string[] Tags{ get; set; }

        /// <summary>
        /// <p>参数改写规则</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelRewriteRules")]
        public AIGWModelRewriteRule[] ModelRewriteRules{ get; set; }

        /// <summary>
        /// <p>模型自定义供应商名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomProviderName")]
        public string CustomProviderName{ get; set; }

        /// <summary>
        /// <p>模型自定义供应商 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomProviderId")]
        public string CustomProviderId{ get; set; }

        /// <summary>
        /// <p>外部服务来源ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalInstanceId")]
        public string ExternalInstanceId{ get; set; }

        /// <summary>
        /// <p>其他参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtParams")]
        public KeyValue[] ExtParams{ get; set; }

        /// <summary>
        /// <p>密钥轮转开关</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyRotationEnabled")]
        public bool? KeyRotationEnabled{ get; set; }

        /// <summary>
        /// <p>密钥轮转周期单位：天数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyRotationPeriodDays")]
        public ulong? KeyRotationPeriodDays{ get; set; }

        /// <summary>
        /// <p>来源服务 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceId")]
        public string SourceId{ get; set; }

        /// <summary>
        /// <p>命名空间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string Namespace{ get; set; }

        /// <summary>
        /// <p>服务名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceName")]
        public string ServiceName{ get; set; }

        /// <summary>
        /// <p>协议类型，如 OpenAI、Custom。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// <p>负载均衡配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalanceConfig")]
        public AIGWLoadBalanceConfig LoadBalanceConfig{ get; set; }

        /// <summary>
        /// <p>智能负载均衡配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmartBalance")]
        public AIGWSmartBalanceConfig SmartBalance{ get; set; }

        /// <summary>
        /// <p>内容长度限制配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LengthLimitConfig")]
        public AIGWLengthLimitConfig LengthLimitConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "ServiceType", this.ServiceType);
            this.SetParamSimple(map, prefix + "ModelProvider", this.ModelProvider);
            this.SetParamSimple(map, prefix + "ModelProtocol", this.ModelProtocol);
            this.SetParamSimple(map, prefix + "ModelSelector", this.ModelSelector);
            this.SetParamArraySimple(map, prefix + "SecretKeyIds.", this.SecretKeyIds);
            this.SetParamSimple(map, prefix + "DefaultModel", this.DefaultModel);
            this.SetParamSimple(map, prefix + "EnableModelFallback", this.EnableModelFallback);
            this.SetParamObj(map, prefix + "ModelFallbackRule.", this.ModelFallbackRule);
            this.SetParamSimple(map, prefix + "EnableModelParamCheck", this.EnableModelParamCheck);
            this.SetParamObj(map, prefix + "ModelParamCheckRule.", this.ModelParamCheckRule);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "UpstreamURL", this.UpstreamURL);
            this.SetParamSimple(map, prefix + "ConnectTimeout", this.ConnectTimeout);
            this.SetParamSimple(map, prefix + "WriteTimeout", this.WriteTimeout);
            this.SetParamSimple(map, prefix + "ReadTimeout", this.ReadTimeout);
            this.SetParamSimple(map, prefix + "Retries", this.Retries);
            this.SetParamSimple(map, prefix + "UpstreamUrlMode", this.UpstreamUrlMode);
            this.SetParamSimple(map, prefix + "SNI", this.SNI);
            this.SetParamObj(map, prefix + "QuotaLimit.", this.QuotaLimit);
            this.SetParamArraySimple(map, prefix + "Tags.", this.Tags);
            this.SetParamArrayObj(map, prefix + "ModelRewriteRules.", this.ModelRewriteRules);
            this.SetParamSimple(map, prefix + "CustomProviderName", this.CustomProviderName);
            this.SetParamSimple(map, prefix + "CustomProviderId", this.CustomProviderId);
            this.SetParamSimple(map, prefix + "ExternalInstanceId", this.ExternalInstanceId);
            this.SetParamArrayObj(map, prefix + "ExtParams.", this.ExtParams);
            this.SetParamSimple(map, prefix + "KeyRotationEnabled", this.KeyRotationEnabled);
            this.SetParamSimple(map, prefix + "KeyRotationPeriodDays", this.KeyRotationPeriodDays);
            this.SetParamSimple(map, prefix + "SourceId", this.SourceId);
            this.SetParamSimple(map, prefix + "Namespace", this.Namespace);
            this.SetParamSimple(map, prefix + "ServiceName", this.ServiceName);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamObj(map, prefix + "LoadBalanceConfig.", this.LoadBalanceConfig);
            this.SetParamObj(map, prefix + "SmartBalance.", this.SmartBalance);
            this.SetParamObj(map, prefix + "LengthLimitConfig.", this.LengthLimitConfig);
        }
    }
}

