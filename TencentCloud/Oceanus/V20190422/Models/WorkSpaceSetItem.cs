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

namespace TencentCloud.Oceanus.V20190422.Models
{
    using System.Collections.Generic;

    public class WorkSpaceSetItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>工作空间 SerialId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SerialId")]
        public string SerialId{ get; set; }

        /// <summary>
        /// <p>用户 APPID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public long? AppId{ get; set; }

        /// <summary>
        /// <p>主账号 UIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUin")]
        public string OwnerUin{ get; set; }

        /// <summary>
        /// <p>创建者 UIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatorUin")]
        public string CreatorUin{ get; set; }

        /// <summary>
        /// <p>工作空间名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkSpaceName")]
        public string WorkSpaceName{ get; set; }

        /// <summary>
        /// <p>区域</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>更新时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>1 未初始化 2 可用  -1 已删除</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>工作空间描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>工作空间包含集群信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterGroupSetItem")]
        public ClusterGroupSetItem[] ClusterGroupSetItem{ get; set; }

        /// <summary>
        /// <p>工作空间角色的信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleAuth")]
        public RoleAuth[] RoleAuth{ get; set; }

        /// <summary>
        /// <p>工作空间成员数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleAuthCount")]
        public long? RoleAuthCount{ get; set; }

        /// <summary>
        /// <p>工作空间 SerialId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkSpaceId")]
        public string WorkSpaceId{ get; set; }

        /// <summary>
        /// <p>1</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobsCount")]
        public long? JobsCount{ get; set; }

        /// <summary>
        /// <p>空间标签</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SerialId", this.SerialId);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "OwnerUin", this.OwnerUin);
            this.SetParamSimple(map, prefix + "CreatorUin", this.CreatorUin);
            this.SetParamSimple(map, prefix + "WorkSpaceName", this.WorkSpaceName);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamArrayObj(map, prefix + "ClusterGroupSetItem.", this.ClusterGroupSetItem);
            this.SetParamArrayObj(map, prefix + "RoleAuth.", this.RoleAuth);
            this.SetParamSimple(map, prefix + "RoleAuthCount", this.RoleAuthCount);
            this.SetParamSimple(map, prefix + "WorkSpaceId", this.WorkSpaceId);
            this.SetParamSimple(map, prefix + "JobsCount", this.JobsCount);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
        }
    }
}

