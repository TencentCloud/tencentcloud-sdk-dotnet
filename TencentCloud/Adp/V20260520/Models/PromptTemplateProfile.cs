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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class PromptTemplateProfile : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>分类</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Category")]
        public PromptTemplateCategory Category{ get; set; }

        /// <summary>
        /// <p>描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>模板名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>提示词模板ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PromptTemplateId")]
        public string PromptTemplateId{ get; set; }

        /// <summary>
        /// <p>模板类型。1-预置模板, 2-自定义模板</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PromptTemplateType")]
        public long? PromptTemplateType{ get; set; }

        /// <summary>
        /// <p>空间ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceId")]
        public string SpaceId{ get; set; }

        /// <summary>
        /// <p>审计信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Audit")]
        public Audit Audit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Category.", this.Category);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "PromptTemplateId", this.PromptTemplateId);
            this.SetParamSimple(map, prefix + "PromptTemplateType", this.PromptTemplateType);
            this.SetParamSimple(map, prefix + "SpaceId", this.SpaceId);
            this.SetParamObj(map, prefix + "Audit.", this.Audit);
        }
    }
}

