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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class UpdateAnalysisSpaceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>分析空间唯一标识。可通过 CreateAnalysisSpace 的返回值、ListAnalysisSpaces 列表项或 GetAnalysisSpace 返回值获取。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnalysisSpaceId")]
        public string AnalysisSpaceId{ get; set; }

        /// <summary>
        /// <p>工作空间 ID。可从当前 DataBuddy 工作空间上下文获取。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>示例问题列表（必填，采用全量覆盖语义）。调用方必须完整回传当前列表；传空数组 [] 表示清空。最多 20 条，单条长度不超过 500 字符。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExampleQuestions")]
        public string[] ExampleQuestions{ get; set; }

        /// <summary>
        /// <p>分析空间名称（可选；传入则更新；1.UTF-8 不超过255字节（大约85个汉字。2.不含/或\。3.ASCII 控制字符范围（0-31和 127）。4.去掉首尾空格后不能是.或..））</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>分析空间描述（可选；传入则更新）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>分析空间计算资源id（通过listComputeResources接口获取）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComputeResourceId")]
        public string ComputeResourceId{ get; set; }

        /// <summary>
        /// <p>计算资源类型标签（SPARK/DORIS）（通过listComputeResources接口获取）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterType")]
        public string ClusterType{ get; set; }

        /// <summary>
        /// <p>嵌出页首页图片 URL（可选；华莱士嵌出界面优化需求）。proto3 optional PATCH 三态：未传→不修改（保留原值）；显式传空串→清空首页图片（回到未上传态）；显式传非空→更新首页图片 URL。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HomepageImage")]
        public string HomepageImage{ get; set; }

        /// <summary>
        /// <p>嵌出页首页欢迎语（可选；华莱士嵌出界面优化需求）。proto3 optional PATCH 三态（语义同 HomepageImage）；建议 ≤ 30 字。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WelcomeMessage")]
        public string WelcomeMessage{ get; set; }

        /// <summary>
        /// <p>是否展示sql（0-不展示，1-展示），默认1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShowSql")]
        public long? ShowSql{ get; set; }

        /// <summary>
        /// <p>用户头像（只接受cos白名单cos.wedata3.hos以及随机头像CDN：cloudcache.tencent-cloud.com/qcloud/ui/static/We_Data/*.png）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Avatar")]
        public string Avatar{ get; set; }

        /// <summary>
        /// <p>分析报告偏好（可选）：TRACEABLE=分析溯源，PRESENTATION=汇报与分享；未传表示不修改。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReportStyle")]
        public string ReportStyle{ get; set; }

        /// <summary>
        /// <p>未传不修改模型策略。提交时须携带版本及至少一项变更。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelPolicyPatch")]
        public AnalysisAgentModelPolicyPatch ModelPolicyPatch{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AnalysisSpaceId", this.AnalysisSpaceId);
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamArraySimple(map, prefix + "ExampleQuestions.", this.ExampleQuestions);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "ComputeResourceId", this.ComputeResourceId);
            this.SetParamSimple(map, prefix + "ClusterType", this.ClusterType);
            this.SetParamSimple(map, prefix + "HomepageImage", this.HomepageImage);
            this.SetParamSimple(map, prefix + "WelcomeMessage", this.WelcomeMessage);
            this.SetParamSimple(map, prefix + "ShowSql", this.ShowSql);
            this.SetParamSimple(map, prefix + "Avatar", this.Avatar);
            this.SetParamSimple(map, prefix + "ReportStyle", this.ReportStyle);
            this.SetParamObj(map, prefix + "ModelPolicyPatch.", this.ModelPolicyPatch);
        }
    }
}

