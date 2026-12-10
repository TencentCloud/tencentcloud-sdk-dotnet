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

namespace TencentCloud.Bi.V20220105.Models
{
    using System.Collections.Generic;

    public class DescribeResourceUserGroupPageListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 项目Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public long? ProjectId{ get; set; }

        /// <summary>
        /// 页面Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageId")]
        public long? PageId{ get; set; }

        /// <summary>
        /// 资源类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// 是否分页
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllPage")]
        public long? AllPage{ get; set; }

        /// <summary>
        /// 模糊搜索关键字
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keyword")]
        public string Keyword{ get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNo")]
        public long? PageNo{ get; set; }

        /// <summary>
        /// 每页条数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// 标签过滤条件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagValueList")]
        public ResourceTagValue[] TagValueList{ get; set; }

        /// <summary>
        /// 角色
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModuleCollection")]
        public string ModuleCollection{ get; set; }

        /// <summary>
        /// 是否授权
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceValue")]
        public string ResourceValue{ get; set; }

        /// <summary>
        /// 权限类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceName")]
        public string ResourceName{ get; set; }

        /// <summary>
        /// 父id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentId")]
        public long? ParentId{ get; set; }

        /// <summary>
        /// 资源id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EntityId")]
        public long? EntityId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "PageId", this.PageId);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "AllPage", this.AllPage);
            this.SetParamSimple(map, prefix + "Keyword", this.Keyword);
            this.SetParamSimple(map, prefix + "PageNo", this.PageNo);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamArrayObj(map, prefix + "TagValueList.", this.TagValueList);
            this.SetParamSimple(map, prefix + "ModuleCollection", this.ModuleCollection);
            this.SetParamSimple(map, prefix + "ResourceValue", this.ResourceValue);
            this.SetParamSimple(map, prefix + "ResourceName", this.ResourceName);
            this.SetParamSimple(map, prefix + "ParentId", this.ParentId);
            this.SetParamSimple(map, prefix + "EntityId", this.EntityId);
        }
    }
}

