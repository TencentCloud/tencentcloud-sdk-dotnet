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

    public class GetAnalysisSpaceRsp : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>分析空间唯一标识。由 CreateAnalysisSpace 创建成功后返回；也可从 ListAnalysisSpaces 列表项或 GetAnalysisSpace 返回值获取。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnalysisSpaceId")]
        public string AnalysisSpaceId{ get; set; }

        /// <summary>
        /// <p>分析空间名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>分析空间描述（可能为空串）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>创建人 UIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateUserUin")]
        public string CreateUserUin{ get; set; }

        /// <summary>
        /// <p>创建时间，毫秒级 Unix 时间戳（如 1784616382163）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>最近修改人 UIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateUserUin")]
        public string UpdateUserUin{ get; set; }

        /// <summary>
        /// <p>最近修改时间，毫秒级 Unix 时间戳（如 1784616382163）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// <p>示例问题列表（无示例问题时为空数组 []）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExampleQuestions")]
        public string[] ExampleQuestions{ get; set; }

        /// <summary>
        /// <p>当前用户对该分析空间的权限信息（仅供 UI 展示，非鉴权依据）。权限服务异常时为 null，前端应按最小权限兜底</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PermissionInfo")]
        public AnalysisSpacePermissionInfo PermissionInfo{ get; set; }

        /// <summary>
        /// <p>绑定的私有知识库 ID（只要分析空间存在，此字段一定非空）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KbId")]
        public string KbId{ get; set; }

        /// <summary>
        /// <p>分析空间类型，枚举值：1=普通空间（默认），2=临时分析空间（DataBuddy 一次性会话等临时场景）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceType")]
        public long? SpaceType{ get; set; }

        /// <summary>
        /// <p>计算资源id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComputeResourceId")]
        public string ComputeResourceId{ get; set; }

        /// <summary>
        /// <p>计算资源id类型（SPARK/DORIS）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterType")]
        public string ClusterType{ get; set; }

        /// <summary>
        /// <p>嵌出页首页图片 URL（华莱士嵌出界面优化需求）；空串表示未设置。DB 直读，展示在嵌出页首页中部品牌图区。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HomepageImage")]
        public string HomepageImage{ get; set; }

        /// <summary>
        /// <p>嵌出页首页欢迎语（华莱士嵌出界面优化需求）；空串表示未设置（首页不展示）。DB 直读，展示在嵌出页首页顶部标题下方；建议 ≤ 30 字。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WelcomeMessage")]
        public string WelcomeMessage{ get; set; }

        /// <summary>
        /// <p>sql是否展示（1-展示，0-不展示），默认1</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShowSql")]
        public long? ShowSql{ get; set; }

        /// <summary>
        /// <p>负责人名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerName")]
        public string OwnerName{ get; set; }

        /// <summary>
        /// <p>用户头像</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Avatar")]
        public string Avatar{ get; set; }

        /// <summary>
        /// 健康度汇总（2026-11）；HealthStatus=UNCHECKED 表示从未成功检查过或结果已过期。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Health")]
        public AnalysisAgentHealth Health{ get; set; }

        /// <summary>
        /// <p>数据资产准备状态：READY（就绪）/ PREPARING（准备中，不能对话、不能再次编辑资源）/ FAILED（准备失败，资源已回滚到提交前）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrepareStatus")]
        public string PrepareStatus{ get; set; }

        /// <summary>
        /// <p>最近一次准备失败的原因，仅 FAILED 时有值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrepareError")]
        public string PrepareError{ get; set; }

        /// <summary>
        /// <p>分析报告偏好：TRACEABLE=分析溯源，PRESENTATION=汇报与分享。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReportStyle")]
        public string ReportStyle{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AnalysisSpaceId", this.AnalysisSpaceId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "CreateUserUin", this.CreateUserUin);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateUserUin", this.UpdateUserUin);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamArraySimple(map, prefix + "ExampleQuestions.", this.ExampleQuestions);
            this.SetParamObj(map, prefix + "PermissionInfo.", this.PermissionInfo);
            this.SetParamSimple(map, prefix + "KbId", this.KbId);
            this.SetParamSimple(map, prefix + "SpaceType", this.SpaceType);
            this.SetParamSimple(map, prefix + "ComputeResourceId", this.ComputeResourceId);
            this.SetParamSimple(map, prefix + "ClusterType", this.ClusterType);
            this.SetParamSimple(map, prefix + "HomepageImage", this.HomepageImage);
            this.SetParamSimple(map, prefix + "WelcomeMessage", this.WelcomeMessage);
            this.SetParamSimple(map, prefix + "ShowSql", this.ShowSql);
            this.SetParamSimple(map, prefix + "OwnerName", this.OwnerName);
            this.SetParamSimple(map, prefix + "Avatar", this.Avatar);
            this.SetParamObj(map, prefix + "Health.", this.Health);
            this.SetParamSimple(map, prefix + "PrepareStatus", this.PrepareStatus);
            this.SetParamSimple(map, prefix + "PrepareError", this.PrepareError);
            this.SetParamSimple(map, prefix + "ReportStyle", this.ReportStyle);
        }
    }
}

