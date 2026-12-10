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

    public class ComparisonTaskGroup : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 模型身份
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public ComparisonModelIdentity Model{ get; set; }

        /// <summary>
        /// 评测类别，QUALITY 为效果评测、EFFICIENCY 为性能评测
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Category")]
        public string Category{ get; set; }

        /// <summary>
        /// 该分组使用的评测模板
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Template")]
        public ComparisonTemplateBrief Template{ get; set; }

        /// <summary>
        /// 当前用于对比的执行记录；请求未指定时取该分组排序第一的执行记录
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentTask")]
        public ComparisonTaskOption CurrentTask{ get; set; }

        /// <summary>
        /// 当前分组全部有权限、状态为 COMPLETED 的 execution 元信息
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tasks")]
        public ComparisonTaskOption[] Tasks{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Model.", this.Model);
            this.SetParamSimple(map, prefix + "Category", this.Category);
            this.SetParamObj(map, prefix + "Template.", this.Template);
            this.SetParamObj(map, prefix + "CurrentTask.", this.CurrentTask);
            this.SetParamArrayObj(map, prefix + "Tasks.", this.Tasks);
        }
    }
}

