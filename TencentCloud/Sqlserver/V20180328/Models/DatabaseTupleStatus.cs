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

    public class DatabaseTupleStatus : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 发布数据库名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublishDatabase")]
        public string PublishDatabase{ get; set; }

        /// <summary>
        /// 订阅数据库名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubscribeDatabase")]
        public string SubscribeDatabase{ get; set; }

        /// <summary>
        /// 最近一次同步时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastSyncTime")]
        public string LastSyncTime{ get; set; }

        /// <summary>
        /// 数据库之间的发布订阅状态 running，success，fail，unknow
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PublishDatabase", this.PublishDatabase);
            this.SetParamSimple(map, prefix + "SubscribeDatabase", this.SubscribeDatabase);
            this.SetParamSimple(map, prefix + "LastSyncTime", this.LastSyncTime);
            this.SetParamSimple(map, prefix + "Status", this.Status);
        }
    }
}

