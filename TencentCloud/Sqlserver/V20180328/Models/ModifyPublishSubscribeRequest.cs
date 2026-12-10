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

namespace TencentCloud.Sqlserver.V20180328.Models
{
    using System.Collections.Generic;

    public class ModifyPublishSubscribeRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例ID，例如：mssql-dg32dcv
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 发布订阅ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublishSubscribeId")]
        public long? PublishSubscribeId{ get; set; }

        /// <summary>
        /// 修改的数据库订阅发布关系集合
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabaseTupleSet")]
        public ModifyDataBaseTuple[] DatabaseTupleSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "PublishSubscribeId", this.PublishSubscribeId);
            this.SetParamArrayObj(map, prefix + "DatabaseTupleSet.", this.DatabaseTupleSet);
        }
    }
}

