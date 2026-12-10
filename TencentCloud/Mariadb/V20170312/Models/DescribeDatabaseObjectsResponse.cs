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

namespace TencentCloud.Mariadb.V20170312.Models
{
    using System.Collections.Generic;

    public class DescribeDatabaseObjectsResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 透传入参。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 数据库名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbName")]
        public string DbName{ get; set; }

        /// <summary>
        /// 表列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tables")]
        public DatabaseTable[] Tables{ get; set; }

        /// <summary>
        /// 视图列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Views")]
        public DatabaseView[] Views{ get; set; }

        /// <summary>
        /// 存储过程列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Procs")]
        public DatabaseProcedure[] Procs{ get; set; }

        /// <summary>
        /// 函数列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Funcs")]
        public DatabaseFunction[] Funcs{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "DbName", this.DbName);
            this.SetParamArrayObj(map, prefix + "Tables.", this.Tables);
            this.SetParamArrayObj(map, prefix + "Views.", this.Views);
            this.SetParamArrayObj(map, prefix + "Procs.", this.Procs);
            this.SetParamArrayObj(map, prefix + "Funcs.", this.Funcs);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

