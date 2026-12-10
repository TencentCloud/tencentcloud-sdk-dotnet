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

    public class DescribeDeviceGroupMembersRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// true - 查询已在该资产组的资产，false - 查询未在该资产组的资产
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bound")]
        public bool? Bound{ get; set; }

        /// <summary>
        /// 资产组ID，Id和IdSet二选一
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong? Id{ get; set; }

        /// <summary>
        /// 资产组ID集合，传Id，IdSet不生效。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdSet")]
        public ulong?[] IdSet{ get; set; }

        /// <summary>
        /// 资产名或资产IP，模糊查询
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 主机绑定的堡垒机服务ID集合  未绑定的通过Filters进行传递
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceIdSet")]
        public string[] ResourceIdSet{ get; set; }

        /// <summary>
        /// 分页偏移位置，默认值为0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// 每页条目数，默认20, 最大500
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// 资产类型，1 - Linux，2 - Windows，3 - MySQL，4 - SQLServer
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Kind")]
        public ulong? Kind{ get; set; }

        /// <summary>
        /// 资产类型集合，1 - Linux，2 - Windows，3 - MySQL，4 - SQLServer
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KindSet")]
        public ulong?[] KindSet{ get; set; }

        /// <summary>
        /// 所属部门ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DepartmentId")]
        public string DepartmentId{ get; set; }

        /// <summary>
        /// 过滤条件,支持 BindingStatus｜VpcId ｜InstanceId ｜DeviceAccount ｜ManageDimension｜DomainId｜Ip｜Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }

        /// <summary>
        /// 过滤条件，可按照标签键、标签进行过滤。如果同时指定标签键和标签过滤条件，它们之间为“AND”的关系
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagFilters")]
        public TagFilter[] TagFilters{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Bound", this.Bound);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamArraySimple(map, prefix + "IdSet.", this.IdSet);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamArraySimple(map, prefix + "ResourceIdSet.", this.ResourceIdSet);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Kind", this.Kind);
            this.SetParamArraySimple(map, prefix + "KindSet.", this.KindSet);
            this.SetParamSimple(map, prefix + "DepartmentId", this.DepartmentId);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamArrayObj(map, prefix + "TagFilters.", this.TagFilters);
        }
    }
}

