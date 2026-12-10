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

namespace TencentCloud.Lke.V20231130.Models
{
    using System.Collections.Generic;

    public class ModelInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>模型名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// <p>模型描述</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelDesc")]
        public string ModelDesc{ get; set; }

        /// <summary>
        /// <p>模型名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AliasName")]
        public string AliasName{ get; set; }

        /// <summary>
        /// <p>资源状态 1：资源可用；2：资源已用尽</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceStatus")]
        public ulong? ResourceStatus{ get; set; }

        /// <summary>
        /// <p>提示词内容字符限制</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PromptWordsLimit")]
        public string PromptWordsLimit{ get; set; }

        /// <summary>
        /// <p>通过核心采样控制内容生成的多样性，较高的Top P值会导致生成更多样的内容</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopP")]
        public ModelParameter TopP{ get; set; }

        /// <summary>
        /// <p>温度控制随机性</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Temperature")]
        public ModelParameter Temperature{ get; set; }

        /// <summary>
        /// <p>最多能生成的token数量</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxTokens")]
        public ModelParameter MaxTokens{ get; set; }

        /// <summary>
        /// <p>模型来源 Hunyuan：腾讯混元大模型,Industry：腾讯云行业大模型,Experience：新模型体验,Custom自定义模型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }

        /// <summary>
        /// <p>模型图标</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Icon")]
        public string Icon{ get; set; }

        /// <summary>
        /// <p>是否免费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsFree")]
        public bool? IsFree{ get; set; }

        /// <summary>
        /// <p>模型对话框可输入的上限</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputLenLimit")]
        public ulong? InputLenLimit{ get; set; }

        /// <summary>
        /// <p>支持工作流的类型 0:模型不支持; 1: 模型支持工作流； 2： 模型支持效果不佳；</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportWorkflowStatus")]
        public ulong? SupportWorkflowStatus{ get; set; }

        /// <summary>
        /// <p>模型类别 generate：生成模型，thought：思考模型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelCategory")]
        public string ModelCategory{ get; set; }

        /// <summary>
        /// <p>是否默认模型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDefault")]
        public bool? IsDefault{ get; set; }

        /// <summary>
        /// <p>角色提示词输入长度限制</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleLenLimit")]
        public ulong? RoleLenLimit{ get; set; }

        /// <summary>
        /// <p>是否专属并发模型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsExclusive")]
        public bool? IsExclusive{ get; set; }

        /// <summary>
        /// <p>模型支持智能通话效果</p><p>枚举值：</p><ul><li>0： 模型不支持</li><li>1： 模型支持ai通话</li><li>2： 模型ai通话支持效果不佳</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportAiCallStatus")]
        public ulong? SupportAiCallStatus{ get; set; }

        /// <summary>
        /// <p>专属并发数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Concurrency")]
        public ulong? Concurrency{ get; set; }

        /// <summary>
        /// <p>模型标签</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelTags")]
        public string[] ModelTags{ get; set; }

        /// <summary>
        /// <p>模型超参定义</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelParams")]
        public ModelParameter[] ModelParams{ get; set; }

        /// <summary>
        /// <p>提供商名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProviderName")]
        public string ProviderName{ get; set; }

        /// <summary>
        /// <p>提供商别名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProviderAliasName")]
        public string ProviderAliasName{ get; set; }

        /// <summary>
        /// <p>提供商类型 Self:提供商，Custom：自定义模型提供商，Third：第三方模型提供商</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProviderType")]
        public string ProviderType{ get; set; }

        /// <summary>
        /// <p>是否关闭模型超参</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCloseModelParams")]
        public bool? IsCloseModelParams{ get; set; }

        /// <summary>
        /// <p>是否支持深度思考</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDeepThinking")]
        public bool? IsDeepThinking{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "ModelDesc", this.ModelDesc);
            this.SetParamSimple(map, prefix + "AliasName", this.AliasName);
            this.SetParamSimple(map, prefix + "ResourceStatus", this.ResourceStatus);
            this.SetParamSimple(map, prefix + "PromptWordsLimit", this.PromptWordsLimit);
            this.SetParamObj(map, prefix + "TopP.", this.TopP);
            this.SetParamObj(map, prefix + "Temperature.", this.Temperature);
            this.SetParamObj(map, prefix + "MaxTokens.", this.MaxTokens);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "Icon", this.Icon);
            this.SetParamSimple(map, prefix + "IsFree", this.IsFree);
            this.SetParamSimple(map, prefix + "InputLenLimit", this.InputLenLimit);
            this.SetParamSimple(map, prefix + "SupportWorkflowStatus", this.SupportWorkflowStatus);
            this.SetParamSimple(map, prefix + "ModelCategory", this.ModelCategory);
            this.SetParamSimple(map, prefix + "IsDefault", this.IsDefault);
            this.SetParamSimple(map, prefix + "RoleLenLimit", this.RoleLenLimit);
            this.SetParamSimple(map, prefix + "IsExclusive", this.IsExclusive);
            this.SetParamSimple(map, prefix + "SupportAiCallStatus", this.SupportAiCallStatus);
            this.SetParamSimple(map, prefix + "Concurrency", this.Concurrency);
            this.SetParamArraySimple(map, prefix + "ModelTags.", this.ModelTags);
            this.SetParamArrayObj(map, prefix + "ModelParams.", this.ModelParams);
            this.SetParamSimple(map, prefix + "ProviderName", this.ProviderName);
            this.SetParamSimple(map, prefix + "ProviderAliasName", this.ProviderAliasName);
            this.SetParamSimple(map, prefix + "ProviderType", this.ProviderType);
            this.SetParamSimple(map, prefix + "IsCloseModelParams", this.IsCloseModelParams);
            this.SetParamSimple(map, prefix + "IsDeepThinking", this.IsDeepThinking);
        }
    }
}

