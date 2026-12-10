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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class SlowQueriesItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 执行时间戳
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timestamp")]
        public long? Timestamp{ get; set; }

        /// <summary>
        /// 执行时长，单位秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryTime")]
        public float? QueryTime{ get; set; }

        /// <summary>
        /// sql语句
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SqlText")]
        public string SqlText{ get; set; }

        /// <summary>
        /// 客户端host
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserHost")]
        public string UserHost{ get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserName")]
        public string UserName{ get; set; }

        /// <summary>
        /// 数据库名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Database")]
        public string Database{ get; set; }

        /// <summary>
        /// 锁时长，单位秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LockTime")]
        public float? LockTime{ get; set; }

        /// <summary>
        /// 扫描行数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RowsExamined")]
        public long? RowsExamined{ get; set; }

        /// <summary>
        /// 返回行数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RowsSent")]
        public long? RowsSent{ get; set; }

        /// <summary>
        /// sql模板
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SqlTemplate")]
        public string SqlTemplate{ get; set; }

        /// <summary>
        /// sql语句md5
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SqlMd5")]
        public string SqlMd5{ get; set; }

        /// <summary>
        /// 远程读取次数
        /// 数据库内核版本大于3.1.12
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncReadCountRemote")]
        public long? SyncReadCountRemote{ get; set; }

        /// <summary>
        /// 远程读取的字节数
        /// 数据库内核版本大于3.1.12
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncReadBytesRemote")]
        public long? SyncReadBytesRemote{ get; set; }

        /// <summary>
        /// 远程读取所花费的时间（微秒）
        /// 数据库内核版本大于3.1.12
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncReadTimeRemote")]
        public long? SyncReadTimeRemote{ get; set; }

        /// <summary>
        /// 远程写入次数
        /// 数据库内核版本大于3.1.12
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncWriteCountRemote")]
        public long? SyncWriteCountRemote{ get; set; }

        /// <summary>
        /// 远程写入的字节数。
        /// 数据库内核版本大于3.1.12
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncWriteBytesRemote")]
        public long? SyncWriteBytesRemote{ get; set; }

        /// <summary>
        /// 远程写入所花费的时间（微秒）。
        /// 数据库内核版本大于3.1.12
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncWriteTimeRemote")]
        public long? SyncWriteTimeRemote{ get; set; }

        /// <summary>
        /// 事务提交延迟（微秒）
        /// 数据库内核版本大于3.1.12
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrxCommitDelay")]
        public long? TrxCommitDelay{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Timestamp", this.Timestamp);
            this.SetParamSimple(map, prefix + "QueryTime", this.QueryTime);
            this.SetParamSimple(map, prefix + "SqlText", this.SqlText);
            this.SetParamSimple(map, prefix + "UserHost", this.UserHost);
            this.SetParamSimple(map, prefix + "UserName", this.UserName);
            this.SetParamSimple(map, prefix + "Database", this.Database);
            this.SetParamSimple(map, prefix + "LockTime", this.LockTime);
            this.SetParamSimple(map, prefix + "RowsExamined", this.RowsExamined);
            this.SetParamSimple(map, prefix + "RowsSent", this.RowsSent);
            this.SetParamSimple(map, prefix + "SqlTemplate", this.SqlTemplate);
            this.SetParamSimple(map, prefix + "SqlMd5", this.SqlMd5);
            this.SetParamSimple(map, prefix + "SyncReadCountRemote", this.SyncReadCountRemote);
            this.SetParamSimple(map, prefix + "SyncReadBytesRemote", this.SyncReadBytesRemote);
            this.SetParamSimple(map, prefix + "SyncReadTimeRemote", this.SyncReadTimeRemote);
            this.SetParamSimple(map, prefix + "SyncWriteCountRemote", this.SyncWriteCountRemote);
            this.SetParamSimple(map, prefix + "SyncWriteBytesRemote", this.SyncWriteBytesRemote);
            this.SetParamSimple(map, prefix + "SyncWriteTimeRemote", this.SyncWriteTimeRemote);
            this.SetParamSimple(map, prefix + "TrxCommitDelay", this.TrxCommitDelay);
        }
    }
}

