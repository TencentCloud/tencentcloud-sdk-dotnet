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

namespace TencentCloud.Ags.V20250920.Models
{
    using System.Collections.Generic;

    public class VolumeTemplate : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>存储模板 ID。</p><p>参数格式：volt-xxxxxxxx。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeTemplateId")]
        public string VolumeTemplateId{ get; set; }

        /// <summary>
        /// <p>存储模板名称。</p><p>参数格式：仅支持小写字母、数字、连字符（-）和下划线（_），且必须以小写字母或数字开头。</p><p>入参限制：长度为 1～128 个字符；同一账号内未删除的模板名称不可重复。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeTemplateName")]
        public string VolumeTemplateName{ get; set; }

        /// <summary>
        /// <p>派生数据卷的访问模式。</p><p>入参限制：AgentCBS 仅支持 ReadWriteOnce。</p><p>枚举值：</p><ul><li>ReadWriteOnce： 同一数据卷同一时间仅允许一个沙箱实例挂载，可读写。</li><li>ReadWriteMany： 支持多个沙箱实例读写。</li><li>ReadOnlyMany： 支持多个沙箱实例只读挂载。</li></ul>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessMode")]
        public string AccessMode{ get; set; }

        /// <summary>
        /// <p>派生数据卷的回收策略。</p><p>入参限制：AgentCBS 仅支持 Retain。</p><p>枚举值：</p><ul><li>Retain： 实例停止后保留数据卷。</li><li>Delete： 实例停止后回收其使用的派生 ReadWriteOnce 数据卷记录，不删除 COS/CFS 中的实际数据。</li></ul><p>ReadWriteMany 和 ReadOnlyMany 数据卷不随单个实例停止自动回收。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReclaimPolicy")]
        public string ReclaimPolicy{ get; set; }

        /// <summary>
        /// <p>存储模板状态。</p><p>枚举值：</p><ul><li>CREATING： 创建中。</li><li>ACTIVE： 可用。</li><li>DELETING： 删除中。</li><li>FAILED： 创建失败。</li></ul>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>存储模板的存储规格。</p><p>入参限制：Cos、Cfs、AgentCbs 必须且只能设置一个，并与 StorageType 对应。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageSpec")]
        public StorageSpec StorageSpec{ get; set; }

        /// <summary>
        /// <p>存储类型。</p><p>入参限制：StorageSpec 中对应类型的字段必须与本字段一致。</p><p>枚举值：</p><ul><li>Cos： COS 对象存储。</li><li>Cfs： CFS 文件存储。</li><li>AgentCbs： AgentCBS 数据盘。</li></ul><p>Agent CFS 同样使用 Cfs 类型。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageType")]
        public string StorageType{ get; set; }

        /// <summary>
        /// <p>派生数据卷的名称模板。</p><p>参数格式：支持 ${reuse_key} 变量，不支持其他变量。新建模板的派生卷名称为“模板名称-替换复用键后的名称模板”。</p><p>入参限制：最长 256 个字符。新建存储模板时必须且只能包含一次 ${reuse_key}；最终派生的数据卷名称不得超过 128 个字符。</p><p>历史模板仍兼容原有命名规则。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeNamePattern")]
        public string VolumeNamePattern{ get; set; }

        /// <summary>
        /// <p>AgentCBS 模板的兼容容量字段。</p><p>参数格式：AgentCBS 容量使用无前导零的正整数加 Gi 后缀。</p><p>入参限制：创建 AgentCBS 模板时应使用 StorageSpec.AgentCbs.Capacity；同时填写本字段时，两者必须一致。</p><p>更新时可通过本字段调整模板容量，仅影响此后新生成的数据卷，复用已有数据卷时容量不变。COS/CFS 不使用本字段限制容量。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultCapacity")]
        public string DefaultCapacity{ get; set; }

        /// <summary>
        /// <p>预留的存储访问角色 ARN。</p><p>入参限制：AgentCBS 不支持填写本字段。</p><p>当前不作为挂载鉴权角色的来源。COS 挂载使用沙箱工具的 RoleArn。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageRoleArn")]
        public string StorageRoleArn{ get; set; }

        /// <summary>
        /// <p>存储模板的资源标签。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>存储模板创建时间。</p><p>参数格式：采用 UTC 时间，格式为 YYYY-MM-DDTHH:mm:ssZ。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedAt")]
        public string CreatedAt{ get; set; }

        /// <summary>
        /// <p>存储模板更新时间。</p><p>参数格式：采用 UTC 时间，格式为 YYYY-MM-DDTHH:mm:ssZ。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedAt")]
        public string UpdatedAt{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VolumeTemplateId", this.VolumeTemplateId);
            this.SetParamSimple(map, prefix + "VolumeTemplateName", this.VolumeTemplateName);
            this.SetParamSimple(map, prefix + "AccessMode", this.AccessMode);
            this.SetParamSimple(map, prefix + "ReclaimPolicy", this.ReclaimPolicy);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamObj(map, prefix + "StorageSpec.", this.StorageSpec);
            this.SetParamSimple(map, prefix + "StorageType", this.StorageType);
            this.SetParamSimple(map, prefix + "VolumeNamePattern", this.VolumeNamePattern);
            this.SetParamSimple(map, prefix + "DefaultCapacity", this.DefaultCapacity);
            this.SetParamSimple(map, prefix + "StorageRoleArn", this.StorageRoleArn);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "CreatedAt", this.CreatedAt);
            this.SetParamSimple(map, prefix + "UpdatedAt", this.UpdatedAt);
        }
    }
}

