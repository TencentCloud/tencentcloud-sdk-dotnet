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

namespace TencentCloud.Wedata.V20250806.Models
{
    using System.Collections.Generic;

    public class DeleteWorkflowPermissionsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 项目id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// 授权实体ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EntityId")]
        public string EntityId{ get; set; }

        /// <summary>
        /// 授权实体类型,folder/workflow
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EntityType")]
        public string EntityType{ get; set; }

        /// <summary>
        /// 删除权限数组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeletePermissionList")]
        public DeleteWorkflowPermission[] DeletePermissionList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "EntityId", this.EntityId);
            this.SetParamSimple(map, prefix + "EntityType", this.EntityType);
            this.SetParamArrayObj(map, prefix + "DeletePermissionList.", this.DeletePermissionList);
        }
    }
}

