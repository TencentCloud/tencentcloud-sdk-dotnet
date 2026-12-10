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

    public class SlowLogData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 语句校验和，用于查询详情
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckSum")]
        public string CheckSum{ get; set; }

        /// <summary>
        /// 数据库名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Db")]
        public string Db{ get; set; }

        /// <summary>
        /// 抽象的SQL语句
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FingerPrint")]
        public string FingerPrint{ get; set; }

        /// <summary>
        /// 平均的锁时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LockTimeAvg")]
        public string LockTimeAvg{ get; set; }

        /// <summary>
        /// 最大锁时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LockTimeMax")]
        public string LockTimeMax{ get; set; }

        /// <summary>
        /// 最小锁时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LockTimeMin")]
        public string LockTimeMin{ get; set; }

        /// <summary>
        /// 锁时间总和
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LockTimeSum")]
        public string LockTimeSum{ get; set; }

        /// <summary>
        /// 查询次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryCount")]
        public string QueryCount{ get; set; }

        /// <summary>
        /// 平均查询时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryTimeAvg")]
        public string QueryTimeAvg{ get; set; }

        /// <summary>
        /// 最大查询时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryTimeMax")]
        public string QueryTimeMax{ get; set; }

        /// <summary>
        /// 最小查询时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryTimeMin")]
        public string QueryTimeMin{ get; set; }

        /// <summary>
        /// 查询时间总和
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryTimeSum")]
        public string QueryTimeSum{ get; set; }

        /// <summary>
        /// 扫描行数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RowsExaminedSum")]
        public string RowsExaminedSum{ get; set; }

        /// <summary>
        /// 发送行数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RowsSentSum")]
        public string RowsSentSum{ get; set; }

        /// <summary>
        /// 最后执行时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TsMax")]
        public string TsMax{ get; set; }

        /// <summary>
        /// 首次执行时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TsMin")]
        public string TsMin{ get; set; }

        /// <summary>
        /// 账号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("User")]
        public string User{ get; set; }

        /// <summary>
        /// 样例Sql
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExampleSql")]
        public string ExampleSql{ get; set; }

        /// <summary>
        /// 账户的域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Host")]
        public string Host{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CheckSum", this.CheckSum);
            this.SetParamSimple(map, prefix + "Db", this.Db);
            this.SetParamSimple(map, prefix + "FingerPrint", this.FingerPrint);
            this.SetParamSimple(map, prefix + "LockTimeAvg", this.LockTimeAvg);
            this.SetParamSimple(map, prefix + "LockTimeMax", this.LockTimeMax);
            this.SetParamSimple(map, prefix + "LockTimeMin", this.LockTimeMin);
            this.SetParamSimple(map, prefix + "LockTimeSum", this.LockTimeSum);
            this.SetParamSimple(map, prefix + "QueryCount", this.QueryCount);
            this.SetParamSimple(map, prefix + "QueryTimeAvg", this.QueryTimeAvg);
            this.SetParamSimple(map, prefix + "QueryTimeMax", this.QueryTimeMax);
            this.SetParamSimple(map, prefix + "QueryTimeMin", this.QueryTimeMin);
            this.SetParamSimple(map, prefix + "QueryTimeSum", this.QueryTimeSum);
            this.SetParamSimple(map, prefix + "RowsExaminedSum", this.RowsExaminedSum);
            this.SetParamSimple(map, prefix + "RowsSentSum", this.RowsSentSum);
            this.SetParamSimple(map, prefix + "TsMax", this.TsMax);
            this.SetParamSimple(map, prefix + "TsMin", this.TsMin);
            this.SetParamSimple(map, prefix + "User", this.User);
            this.SetParamSimple(map, prefix + "ExampleSql", this.ExampleSql);
            this.SetParamSimple(map, prefix + "Host", this.Host);
        }
    }
}

