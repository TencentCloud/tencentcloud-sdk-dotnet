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

namespace TencentCloud.Postgres.V20170312.Models
{
    using System.Collections.Generic;

    public class OpenPostgRESTServiceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DBInstanceId")]
        public string DBInstanceId{ get; set; }

        /// <summary>
        /// <p>是否开启外网</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableWanNet")]
        public bool? EnableWanNet{ get; set; }

        /// <summary>
        /// <p>PostgREST服务参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RestConfig")]
        public ParamEntry[] RestConfig{ get; set; }

        /// <summary>
        /// <p>VPC</p><p>参数格式：私有网络ID，形如vpc-e6w23k31。非必选，不传默认使用实例的vpc</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>私有网络子网ID，形如subnet-51lcif9y。非必选，不传则使用实例的子网</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DBInstanceId", this.DBInstanceId);
            this.SetParamSimple(map, prefix + "EnableWanNet", this.EnableWanNet);
            this.SetParamArrayObj(map, prefix + "RestConfig.", this.RestConfig);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
        }
    }
}

