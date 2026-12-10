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

    public class PublishSubscribe : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 发布订阅ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong? Id{ get; set; }

        /// <summary>
        /// 发布订阅名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 发布实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublishInstanceId")]
        public string PublishInstanceId{ get; set; }

        /// <summary>
        /// 发布实例名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublishInstanceName")]
        public string PublishInstanceName{ get; set; }

        /// <summary>
        /// 发布实例IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublishInstanceIp")]
        public string PublishInstanceIp{ get; set; }

        /// <summary>
        /// 订阅实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubscribeInstanceId")]
        public string SubscribeInstanceId{ get; set; }

        /// <summary>
        /// 订阅实例名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubscribeInstanceName")]
        public string SubscribeInstanceName{ get; set; }

        /// <summary>
        /// 订阅实例IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubscribeInstanceIp")]
        public string SubscribeInstanceIp{ get; set; }

        /// <summary>
        /// 数据库的订阅发布关系集合
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabaseTupleSet")]
        public DatabaseTupleStatus[] DatabaseTupleSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "PublishInstanceId", this.PublishInstanceId);
            this.SetParamSimple(map, prefix + "PublishInstanceName", this.PublishInstanceName);
            this.SetParamSimple(map, prefix + "PublishInstanceIp", this.PublishInstanceIp);
            this.SetParamSimple(map, prefix + "SubscribeInstanceId", this.SubscribeInstanceId);
            this.SetParamSimple(map, prefix + "SubscribeInstanceName", this.SubscribeInstanceName);
            this.SetParamSimple(map, prefix + "SubscribeInstanceIp", this.SubscribeInstanceIp);
            this.SetParamArrayObj(map, prefix + "DatabaseTupleSet.", this.DatabaseTupleSet);
        }
    }
}

