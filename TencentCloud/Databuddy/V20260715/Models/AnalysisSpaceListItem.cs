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

    public class AnalysisSpaceListItem : TencentCloud.Common.AbstractModel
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
        /// <p>分析空间描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>创建人 UIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateUserUin")]
        public string CreateUserUin{ get; set; }

        /// <summary>
        /// <p>创建时间，毫秒级 Unix 时间戳</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>分析空间类型，枚举值：1=普通空间（默认），2=临时分析空间（DataBuddy 一次性会话等临时场景）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceType")]
        public long? SpaceType{ get; set; }

        /// <summary>
        /// <p>分析空间绑定计算资源id</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComputeResourceId")]
        public string ComputeResourceId{ get; set; }

        /// <summary>
        /// <p>分析空间绑定计算资源类型标签</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterType")]
        public string ClusterType{ get; set; }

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
        /// <p>最新更新人uin</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateUserUin")]
        public string UpdateUserUin{ get; set; }

        /// <summary>
        /// <p>最新更新时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// <p>健康度汇总（2026-11），用于列表页健康状态标签。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Health")]
        public AnalysisAgentHealth Health{ get; set; }

        /// <summary>
        /// <p>数据资产准备状态：READY / PREPARING / FAILED；PREPARING 时前端应禁用对话等入口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrepareStatus")]
        public string PrepareStatus{ get; set; }

        /// <summary>
        /// <p>最近一次准备失败的原因，仅 FAILED 时有值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrepareError")]
        public string PrepareError{ get; set; }

        /// <summary>
        /// <p>分析智能体绑定知识库id</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KbId")]
        public string KbId{ get; set; }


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
            this.SetParamSimple(map, prefix + "SpaceType", this.SpaceType);
            this.SetParamSimple(map, prefix + "ComputeResourceId", this.ComputeResourceId);
            this.SetParamSimple(map, prefix + "ClusterType", this.ClusterType);
            this.SetParamSimple(map, prefix + "OwnerName", this.OwnerName);
            this.SetParamSimple(map, prefix + "Avatar", this.Avatar);
            this.SetParamSimple(map, prefix + "UpdateUserUin", this.UpdateUserUin);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamObj(map, prefix + "Health.", this.Health);
            this.SetParamSimple(map, prefix + "PrepareStatus", this.PrepareStatus);
            this.SetParamSimple(map, prefix + "PrepareError", this.PrepareError);
            this.SetParamSimple(map, prefix + "KbId", this.KbId);
        }
    }
}

