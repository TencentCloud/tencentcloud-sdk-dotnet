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

    public class EvaluationTemplate : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>评测模板ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluationTemplateId")]
        public string EvaluationTemplateId{ get; set; }

        /// <summary>
        /// <p>类型：CAPABILITY(功能)、EFFICIENCY(性能)、QUALITY(效果)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Category")]
        public string Category{ get; set; }

        /// <summary>
        /// <p>评测模板名称，不超过60个字符，仅支持中英文、数字、下划线、短横、英文句号和空格，只能以中英文、数字开头</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>【入参】评测模板对评测集的引用，以及独立出来可修改的部分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluationSetReferenceList")]
        public EvaluationSetReference[] EvaluationSetReferenceList{ get; set; }

        /// <summary>
        /// <p>【出参】评测项列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluationSetList")]
        public EvaluationSet[] EvaluationSetList{ get; set; }

        /// <summary>
        /// <p>创建者信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Creator")]
        public UserBriefInfo Creator{ get; set; }

        /// <summary>
        /// <p>负责人列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdministratorList")]
        public UserBriefInfo[] AdministratorList{ get; set; }

        /// <summary>
        /// <p>备注，最大长度512</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>更新时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>重复运行次数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Repetition")]
        public ulong? Repetition{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>评测配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PerformanceEvaluationConfigList")]
        public PerformanceEvaluationConfig[] PerformanceEvaluationConfigList{ get; set; }

        /// <summary>
        /// <p>评测使用资源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobResource")]
        public EvaluationResource JobResource{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EvaluationTemplateId", this.EvaluationTemplateId);
            this.SetParamSimple(map, prefix + "Category", this.Category);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamArrayObj(map, prefix + "EvaluationSetReferenceList.", this.EvaluationSetReferenceList);
            this.SetParamArrayObj(map, prefix + "EvaluationSetList.", this.EvaluationSetList);
            this.SetParamObj(map, prefix + "Creator.", this.Creator);
            this.SetParamArrayObj(map, prefix + "AdministratorList.", this.AdministratorList);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "Repetition", this.Repetition);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamArrayObj(map, prefix + "PerformanceEvaluationConfigList.", this.PerformanceEvaluationConfigList);
            this.SetParamObj(map, prefix + "JobResource.", this.JobResource);
        }
    }
}

