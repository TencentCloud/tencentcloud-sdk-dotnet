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

namespace TencentCloud.Vpc.V20170312.Models
{
    using System.Collections.Generic;

    public class RouteTable : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>VPC实例ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>路由表实例ID，例如：rtb-azd4dt1c。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouteTableId")]
        public string RouteTableId{ get; set; }

        /// <summary>
        /// <p>路由表名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouteTableName")]
        public string RouteTableName{ get; set; }

        /// <summary>
        /// <p>路由表关联关系。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssociationSet")]
        public RouteTableAssociation[] AssociationSet{ get; set; }

        /// <summary>
        /// <p>IPv4路由策略集合。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouteSet")]
        public Route[] RouteSet{ get; set; }

        /// <summary>
        /// <p>是否默认路由表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Main")]
        public bool? Main{ get; set; }

        /// <summary>
        /// <p>创建时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// <p>标签键值对。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagSet")]
        public Tag[] TagSet{ get; set; }

        /// <summary>
        /// <p>local路由是否发布云联网。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocalCidrForCcn")]
        public CidrForCcn[] LocalCidrForCcn{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "RouteTableId", this.RouteTableId);
            this.SetParamSimple(map, prefix + "RouteTableName", this.RouteTableName);
            this.SetParamArrayObj(map, prefix + "AssociationSet.", this.AssociationSet);
            this.SetParamArrayObj(map, prefix + "RouteSet.", this.RouteSet);
            this.SetParamSimple(map, prefix + "Main", this.Main);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamArrayObj(map, prefix + "TagSet.", this.TagSet);
            this.SetParamArrayObj(map, prefix + "LocalCidrForCcn.", this.LocalCidrForCcn);
        }
    }
}

