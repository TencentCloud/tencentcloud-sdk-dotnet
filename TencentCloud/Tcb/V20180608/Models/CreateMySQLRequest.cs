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

namespace TencentCloud.Tcb.V20180608.Models
{
    using System.Collections.Generic;

    public class CreateMySQLRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 云开发环境ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvId")]
        public string EnvId{ get; set; }

        /// <summary>
        /// Db类型: MYSQL
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbInstanceType")]
        public string DbInstanceType{ get; set; }

        /// <summary>
        /// mysql版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MysqlVersion")]
        public string MysqlVersion{ get; set; }

        /// <summary>
        /// vpc Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// 子网ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// 0 区分表名大小写；1 不区分表名大小写(默认)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LowerCaseTableNames")]
        public string LowerCaseTableNames{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EnvId", this.EnvId);
            this.SetParamSimple(map, prefix + "DbInstanceType", this.DbInstanceType);
            this.SetParamSimple(map, prefix + "MysqlVersion", this.MysqlVersion);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "LowerCaseTableNames", this.LowerCaseTableNames);
        }
    }
}

