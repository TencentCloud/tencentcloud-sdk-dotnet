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

namespace TencentCloud.Cdwch.V20200915.Models
{
    using System.Collections.Generic;

    public class BackupTableContent : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 数据库
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Database")]
        public string Database{ get; set; }

        /// <summary>
        /// 表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Table")]
        public string Table{ get; set; }

        /// <summary>
        /// 表总字节数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalBytes")]
        public long? TotalBytes{ get; set; }

        /// <summary>
        /// 虚拟cluster
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VCluster")]
        public string VCluster{ get; set; }

        /// <summary>
        /// 表ip
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ips")]
        public string Ips{ get; set; }

        /// <summary>
        /// zk路径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZooPath")]
        public string ZooPath{ get; set; }

        /// <summary>
        /// cvm的ip地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rip")]
        public string Rip{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Database", this.Database);
            this.SetParamSimple(map, prefix + "Table", this.Table);
            this.SetParamSimple(map, prefix + "TotalBytes", this.TotalBytes);
            this.SetParamSimple(map, prefix + "VCluster", this.VCluster);
            this.SetParamSimple(map, prefix + "Ips", this.Ips);
            this.SetParamSimple(map, prefix + "ZooPath", this.ZooPath);
            this.SetParamSimple(map, prefix + "Rip", this.Rip);
        }
    }
}

