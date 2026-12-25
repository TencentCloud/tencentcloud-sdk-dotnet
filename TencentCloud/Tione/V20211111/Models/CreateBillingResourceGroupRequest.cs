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

    public class CreateBillingResourceGroupRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>资源组名称<br>注意：此字段仅支持英文、数字、下划线 _、短横 -，只能以英文、数字开头，长度为60个字<br>注意：此字段相同地域相同资源组类型下不可同名。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>TI工作空间ID</p><p>使用非默认空间必须填写工作空间ID，使用默认空间无需填写工作空间ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TiProjectId")]
        public string TiProjectId{ get; set; }

        /// <summary>
        /// <p>资源组类型;<br>枚举值:<br>空: 通用, TRAIN: 训练, INFERENCE: 推理</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>资源组标签列表<br>注意：此字段从腾讯云标签服务获取。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagSet")]
        public Tag[] TagSet{ get; set; }

        /// <summary>
        /// <p>纳管资源组类型，可填空、NORMAL、SW</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SWType")]
        public string SWType{ get; set; }

        /// <summary>
        /// <p>调度策略</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleStrategy")]
        public string ScheduleStrategy{ get; set; }

        /// <summary>
        /// <p>是否限制GPU按比例申请资源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GpuPackageEnabled")]
        public bool? GpuPackageEnabled{ get; set; }

        /// <summary>
        /// <p>资源组负责人</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupervisorUins")]
        public string[] SupervisorUins{ get; set; }

        /// <summary>
        /// <p>资源出借范围</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceLendingScopes")]
        public string[] ResourceLendingScopes{ get; set; }

        /// <summary>
        /// <p>是否热备资源组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsHotBackupResourceGroup")]
        public bool? IsHotBackupResourceGroup{ get; set; }

        /// <summary>
        /// <p>需要关联的工作空间ID列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttachedWorkspaceIds")]
        public string[] AttachedWorkspaceIds{ get; set; }

        /// <summary>
        /// <p>是否启用空间编辑, true-启用，false-禁用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceEditEnabled")]
        public bool? SpaceEditEnabled{ get; set; }

        /// <summary>
        /// <p>第三方资源组关联的VpcId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>第三方资源组关联的子网ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// <p>资源组节点来源类型</p><p>枚举值：</p><ul><li>TIDE： 潮汐</li><li>EXCLUSIVE： 独占</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceMode")]
        public string ResourceMode{ get; set; }

        /// <summary>
        /// <p>调度策略模式：form=表单模式，json=JSON模式；不传默认 json</p><p>枚举值：</p><ul><li>form： 表单模式</li><li>json： JSON模式</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleStrategyMode")]
        public string ScheduleStrategyMode{ get; set; }

        /// <summary>
        /// <p>表单模式调度策略参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleStrategyForm")]
        public ScheduleStrategyForm ScheduleStrategyForm{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "TiProjectId", this.TiProjectId);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamArrayObj(map, prefix + "TagSet.", this.TagSet);
            this.SetParamSimple(map, prefix + "SWType", this.SWType);
            this.SetParamSimple(map, prefix + "ScheduleStrategy", this.ScheduleStrategy);
            this.SetParamSimple(map, prefix + "GpuPackageEnabled", this.GpuPackageEnabled);
            this.SetParamArraySimple(map, prefix + "SupervisorUins.", this.SupervisorUins);
            this.SetParamArraySimple(map, prefix + "ResourceLendingScopes.", this.ResourceLendingScopes);
            this.SetParamSimple(map, prefix + "IsHotBackupResourceGroup", this.IsHotBackupResourceGroup);
            this.SetParamArraySimple(map, prefix + "AttachedWorkspaceIds.", this.AttachedWorkspaceIds);
            this.SetParamSimple(map, prefix + "SpaceEditEnabled", this.SpaceEditEnabled);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "ResourceMode", this.ResourceMode);
            this.SetParamSimple(map, prefix + "ScheduleStrategyMode", this.ScheduleStrategyMode);
            this.SetParamObj(map, prefix + "ScheduleStrategyForm.", this.ScheduleStrategyForm);
        }
    }
}

