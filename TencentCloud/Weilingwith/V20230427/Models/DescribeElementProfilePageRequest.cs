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

    public class DescribeElementProfilePageRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 建筑id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BuildingId")]
        public string BuildingId{ get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNumber")]
        public ulong? PageNumber{ get; set; }

        /// <summary>
        /// 页容量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public ulong? PageSize{ get; set; }

        /// <summary>
        /// 项目空间id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// 应用token
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationToken")]
        public string ApplicationToken{ get; set; }

        /// <summary>
        /// 父级构件id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentElementIds")]
        public string[] ParentElementIds{ get; set; }

        /// <summary>
        /// 空间层级
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public ulong? Level{ get; set; }

        /// <summary>
        /// 空间分类代码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceTypeCode")]
        public string SpaceTypeCode{ get; set; }

        /// <summary>
        /// 构件类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EntityTypes")]
        public string[] EntityTypes{ get; set; }

        /// <summary>
        /// 是否包含已删除构件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IncludeDelete")]
        public bool? IncludeDelete{ get; set; }

        /// <summary>
        /// 时间范围-开始
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public ulong? StartTime{ get; set; }

        /// <summary>
        /// 时间范围-结束
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public ulong? EndTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BuildingId", this.BuildingId);
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "ApplicationToken", this.ApplicationToken);
            this.SetParamArraySimple(map, prefix + "ParentElementIds.", this.ParentElementIds);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "SpaceTypeCode", this.SpaceTypeCode);
            this.SetParamArraySimple(map, prefix + "EntityTypes.", this.EntityTypes);
            this.SetParamSimple(map, prefix + "IncludeDelete", this.IncludeDelete);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
        }
    }
}

