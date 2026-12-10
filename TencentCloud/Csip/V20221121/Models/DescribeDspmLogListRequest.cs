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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class DescribeDspmLogListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>集团账号的成员id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

        /// <summary>
        /// <p>限制数目</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// <p>偏移量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// <p>排序方式(desc=倒叙,asc=升序)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sort")]
        public string Sort{ get; set; }

        /// <summary>
        /// <p>排序字段(opTime=时间,dangerLvl=风险等级)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Field")]
        public string Field{ get; set; }

        /// <summary>
        /// <p>风险等级(0-安全,1-低风险,2-中风险,3-高风险,不传全部)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DangerLevel")]
        public string DangerLevel{ get; set; }

        /// <summary>
        /// <p>数据库名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbName")]
        public string DbName{ get; set; }

        /// <summary>
        /// <p>数据库端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbPort")]
        public long? DbPort{ get; set; }

        /// <summary>
        /// <p>数据库 IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbIp")]
        public string DbIp{ get; set; }

        /// <summary>
        /// <p>资产 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetsId")]
        public long? AssetsId{ get; set; }

        /// <summary>
        /// <p>会话 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionId")]
        public string SessionId{ get; set; }

        /// <summary>
        /// <p>客户端 IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientSideIp")]
        public string ClientSideIp{ get; set; }

        /// <summary>
        /// <p>结束时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public long? EndTime{ get; set; }

        /// <summary>
        /// <p>命中规则</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HitRule")]
        public long? HitRule{ get; set; }

        /// <summary>
        /// <p>开始时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public long? StartTime{ get; set; }

        /// <summary>
        /// <p>模糊查询</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FuzzySearch")]
        public string FuzzySearch{ get; set; }

        /// <summary>
        /// <p>用户名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserName")]
        public string UserName{ get; set; }

        /// <summary>
        /// <p>恢复日志id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RestoreLogId")]
        public long? RestoreLogId{ get; set; }

        /// <summary>
        /// <p>客户端</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientName")]
        public string ClientName{ get; set; }

        /// <summary>
        /// <p>流量来源，取值 Agent/Proxy/空；传Agent会返回Agent的日志，传Proxy会返回Proxy日志，两者都传或不传则返回所有</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceTypes")]
        public string[] SourceTypes{ get; set; }

        /// <summary>
        /// <p>表名，长度限制64，多个表名查询的话可以用空格连接</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableName")]
        public string TableName{ get; set; }

        /// <summary>
        /// <p>字段名，长度限制64，多个字段名查询的话可以用空格连接</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FieldName")]
        public string FieldName{ get; set; }

        /// <summary>
        /// <p>SQL 主要类型，DDL, DML, DCL, TCL</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SqlMainTypes")]
        public string[] SqlMainTypes{ get; set; }

        /// <summary>
        /// <p>操作类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SqlType")]
        public string SqlType{ get; set; }

        /// <summary>
        /// <p>影响行数最小值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RowNumMin")]
        public long? RowNumMin{ get; set; }

        /// <summary>
        /// <p>影响行数最大值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RowNumMax")]
        public long? RowNumMax{ get; set; }

        /// <summary>
        /// <p>数据库类型, 支持的值：cdb，mariadb</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbTypes")]
        public string[] DbTypes{ get; set; }

        /// <summary>
        /// <p>返回码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetNo")]
        public long? RetNo{ get; set; }

        /// <summary>
        /// <p>客户端工具</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientDriverName")]
        public string ClientDriverName{ get; set; }

        /// <summary>
        /// <p>客户端端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientPort")]
        public long? ClientPort{ get; set; }

        /// <summary>
        /// <p>审计日志 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogId")]
        public string LogId{ get; set; }

        /// <summary>
        /// <p>风险等级数组(0-安全,1-低风险,2-中风险,3-高风险)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DangerLevels")]
        public long?[] DangerLevels{ get; set; }

        /// <summary>
        /// <p>字段分类</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SensitiveCategoryRule")]
        public string SensitiveCategoryRule{ get; set; }

        /// <summary>
        /// <p>字段分级</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SensitiveLevelRisk")]
        public string SensitiveLevelRisk{ get; set; }

        /// <summary>
        /// <p>客户端MAC</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientMac")]
        public string ClientMac{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Sort", this.Sort);
            this.SetParamSimple(map, prefix + "Field", this.Field);
            this.SetParamSimple(map, prefix + "DangerLevel", this.DangerLevel);
            this.SetParamSimple(map, prefix + "DbName", this.DbName);
            this.SetParamSimple(map, prefix + "DbPort", this.DbPort);
            this.SetParamSimple(map, prefix + "DbIp", this.DbIp);
            this.SetParamSimple(map, prefix + "AssetsId", this.AssetsId);
            this.SetParamSimple(map, prefix + "SessionId", this.SessionId);
            this.SetParamSimple(map, prefix + "ClientSideIp", this.ClientSideIp);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "HitRule", this.HitRule);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "FuzzySearch", this.FuzzySearch);
            this.SetParamSimple(map, prefix + "UserName", this.UserName);
            this.SetParamSimple(map, prefix + "RestoreLogId", this.RestoreLogId);
            this.SetParamSimple(map, prefix + "ClientName", this.ClientName);
            this.SetParamArraySimple(map, prefix + "SourceTypes.", this.SourceTypes);
            this.SetParamSimple(map, prefix + "TableName", this.TableName);
            this.SetParamSimple(map, prefix + "FieldName", this.FieldName);
            this.SetParamArraySimple(map, prefix + "SqlMainTypes.", this.SqlMainTypes);
            this.SetParamSimple(map, prefix + "SqlType", this.SqlType);
            this.SetParamSimple(map, prefix + "RowNumMin", this.RowNumMin);
            this.SetParamSimple(map, prefix + "RowNumMax", this.RowNumMax);
            this.SetParamArraySimple(map, prefix + "DbTypes.", this.DbTypes);
            this.SetParamSimple(map, prefix + "RetNo", this.RetNo);
            this.SetParamSimple(map, prefix + "ClientDriverName", this.ClientDriverName);
            this.SetParamSimple(map, prefix + "ClientPort", this.ClientPort);
            this.SetParamSimple(map, prefix + "LogId", this.LogId);
            this.SetParamArraySimple(map, prefix + "DangerLevels.", this.DangerLevels);
            this.SetParamSimple(map, prefix + "SensitiveCategoryRule", this.SensitiveCategoryRule);
            this.SetParamSimple(map, prefix + "SensitiveLevelRisk", this.SensitiveLevelRisk);
            this.SetParamSimple(map, prefix + "ClientMac", this.ClientMac);
        }
    }
}

