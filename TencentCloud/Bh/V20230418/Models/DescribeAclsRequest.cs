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

namespace TencentCloud.Bh.V20230418.Models
{
    using System.Collections.Generic;

    public class DescribeAclsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>访问权限ID集合</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdSet")]
        public ulong?[] IdSet{ get; set; }

        /// <summary>
        /// <p>访问权限名称，模糊查询，最长64字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>分页偏移位置，默认值为0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// <p>每页条目数量，默认20，最大500</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// <p>是否根据Name进行精确查询，默认值false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Exact")]
        public bool? Exact{ get; set; }

        /// <summary>
        /// <p>有访问权限的用户ID集合</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizedUserIdSet")]
        public ulong?[] AuthorizedUserIdSet{ get; set; }

        /// <summary>
        /// <p>有访问权限的资产ID集合</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizedDeviceIdSet")]
        public ulong?[] AuthorizedDeviceIdSet{ get; set; }

        /// <summary>
        /// <p>有访问权限的应用资产ID集合</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizedAppAssetIdSet")]
        public ulong?[] AuthorizedAppAssetIdSet{ get; set; }

        /// <summary>
        /// <p>访问权限状态</p><p>枚举值：</p><ul><li>0： 所有状态</li><li>1： 已生效</li><li>2： 未生效</li><li>3： 已过期</li></ul><p>默认值：0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// <p>访问权限状态，1 - 已生效，2 - 未生效，3 - 已过期</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusSet")]
        public ulong?[] StatusSet{ get; set; }

        /// <summary>
        /// <p>部门ID，用于过滤属于某个部门的访问权限</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DepartmentId")]
        public string DepartmentId{ get; set; }

        /// <summary>
        /// <p>是否根据AuthorizedDeviceIdSet,对资产账号进行精确匹配，默认false, 设置true时，确保AuthorizedDeviceIdSet只有一个元素</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExactAccount")]
        public bool? ExactAccount{ get; set; }

        /// <summary>
        /// <p>过滤数组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "IdSet.", this.IdSet);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Exact", this.Exact);
            this.SetParamArraySimple(map, prefix + "AuthorizedUserIdSet.", this.AuthorizedUserIdSet);
            this.SetParamArraySimple(map, prefix + "AuthorizedDeviceIdSet.", this.AuthorizedDeviceIdSet);
            this.SetParamArraySimple(map, prefix + "AuthorizedAppAssetIdSet.", this.AuthorizedAppAssetIdSet);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArraySimple(map, prefix + "StatusSet.", this.StatusSet);
            this.SetParamSimple(map, prefix + "DepartmentId", this.DepartmentId);
            this.SetParamSimple(map, prefix + "ExactAccount", this.ExactAccount);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
        }
    }
}

