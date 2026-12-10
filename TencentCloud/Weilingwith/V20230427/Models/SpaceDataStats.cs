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

namespace TencentCloud.Weilingwith.V20230427.Models
{
    using System.Collections.Generic;

    public class SpaceDataStats : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 工作空间ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// 工作空间名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceName")]
        public string WorkspaceName{ get; set; }

        /// <summary>
        /// 楼栋数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BuildingCount")]
        public ulong? BuildingCount{ get; set; }

        /// <summary>
        /// 建筑面积
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BuildingArea")]
        public float? BuildingArea{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "WorkspaceName", this.WorkspaceName);
            this.SetParamSimple(map, prefix + "BuildingCount", this.BuildingCount);
            this.SetParamSimple(map, prefix + "BuildingArea", this.BuildingArea);
        }
    }
}

