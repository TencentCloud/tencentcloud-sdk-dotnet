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

    public class JudgeModel : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 裁判模型名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 裁判模型API来源：
        /// MS：在线服务
        /// URL：第三方URL
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }

        /// <summary>
        /// 在线服务调用信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelServiceAPIInfo")]
        public ModelServiceAPIInfo ModelServiceAPIInfo{ get; set; }

        /// <summary>
        /// 第三方URL调用信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThirdPartyAPIInfo")]
        public ThirdPartyAPIInfo ThirdPartyAPIInfo{ get; set; }

        /// <summary>
        /// 裁判模型的调用参数，JSON
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GenerationParams")]
        public string GenerationParams{ get; set; }

        /// <summary>
        /// 裁判模型打分模板内容
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JudgeTemplateContent")]
        public string JudgeTemplateContent{ get; set; }

        /// <summary>
        /// 调用裁判员模型的SystemPrompt
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemPrompt")]
        public string SystemPrompt{ get; set; }

        /// <summary>
        /// 如果用户从页面创建，本字段记录了打分模板是从哪个内置/自定义打分模板创建的
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateId")]
        public string TemplateId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamObj(map, prefix + "ModelServiceAPIInfo.", this.ModelServiceAPIInfo);
            this.SetParamObj(map, prefix + "ThirdPartyAPIInfo.", this.ThirdPartyAPIInfo);
            this.SetParamSimple(map, prefix + "GenerationParams", this.GenerationParams);
            this.SetParamSimple(map, prefix + "JudgeTemplateContent", this.JudgeTemplateContent);
            this.SetParamSimple(map, prefix + "SystemPrompt", this.SystemPrompt);
            this.SetParamSimple(map, prefix + "TemplateId", this.TemplateId);
        }
    }
}

