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

namespace TencentCloud.Tcaplusdb.V20190823.Models
{
    using System.Collections.Generic;

    public class TableInfoNew : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 表格名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableName")]
        public string TableName{ get; set; }

        /// <summary>
        /// 表格实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableInstanceId")]
        public string TableInstanceId{ get; set; }

        /// <summary>
        /// 表格数据结构类型，如：`GENERIC`或`LIST`
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableType")]
        public string TableType{ get; set; }

        /// <summary>
        /// 表格数据描述语言（IDL）类型，如：`PROTO`或`TDR`
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableIdlType")]
        public string TableIdlType{ get; set; }

        /// <summary>
        /// 表格所属集群ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// 表格所属集群名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterName")]
        public string ClusterName{ get; set; }

        /// <summary>
        /// 表格所属表格组ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableGroupId")]
        public string TableGroupId{ get; set; }

        /// <summary>
        /// 表格所属表格组名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableGroupName")]
        public string TableGroupName{ get; set; }

        /// <summary>
        /// 表格主键字段结构json字符串
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyStruct")]
        public string KeyStruct{ get; set; }

        /// <summary>
        /// 表格非主键字段结构json字符串
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValueStruct")]
        public string ValueStruct{ get; set; }

        /// <summary>
        /// 表格分表因子集合，对PROTO类型表格有效
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShardingKeySet")]
        public string ShardingKeySet{ get; set; }

        /// <summary>
        /// 表格索引键字段集合，对PROTO类型表格有效
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IndexStruct")]
        public string IndexStruct{ get; set; }

        /// <summary>
        /// LIST类型表格元素个数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListElementNum")]
        public ulong? ListElementNum{ get; set; }

        /// <summary>
        /// 表格所关联IDL文件信息列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdlFiles")]
        public IdlFileInfo[] IdlFiles{ get; set; }

        /// <summary>
        /// 表格预留容量（GB）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReservedVolume")]
        public long? ReservedVolume{ get; set; }

        /// <summary>
        /// 表格预留读CU
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReservedReadQps")]
        public long? ReservedReadQps{ get; set; }

        /// <summary>
        /// 表格预留写CU
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReservedWriteQps")]
        public long? ReservedWriteQps{ get; set; }

        /// <summary>
        /// 表格实际数据量大小（MB）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableSize")]
        public long? TableSize{ get; set; }

        /// <summary>
        /// 表格状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 表格创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// 表格最后一次修改时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedTime")]
        public string UpdatedTime{ get; set; }

        /// <summary>
        /// 表格备注信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memo")]
        public string Memo{ get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Error")]
        public ErrorInfo Error{ get; set; }

        /// <summary>
        /// TcaplusDB SDK数据访问接入ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiAccessId")]
        public string ApiAccessId{ get; set; }

        /// <summary>
        /// SORTLIST类型表格排序字段个数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortFieldNum")]
        public long? SortFieldNum{ get; set; }

        /// <summary>
        /// SORTLIST类型表格排序顺序
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortRule")]
        public long? SortRule{ get; set; }

        /// <summary>
        /// 表格分布式索引/缓写、kafka数据订阅信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbClusterInfoStruct")]
        public string DbClusterInfoStruct{ get; set; }

        /// <summary>
        /// 表格Txh备份文件多少天后过期删除
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TxhBackupExpireDay")]
        public ulong? TxhBackupExpireDay{ get; set; }

        /// <summary>
        /// 表格的缓写信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncTableInfo")]
        public SyncTableInfo SyncTableInfo{ get; set; }

        /// <summary>
        /// 表格分片数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShardNum")]
        public ulong? ShardNum{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TableName", this.TableName);
            this.SetParamSimple(map, prefix + "TableInstanceId", this.TableInstanceId);
            this.SetParamSimple(map, prefix + "TableType", this.TableType);
            this.SetParamSimple(map, prefix + "TableIdlType", this.TableIdlType);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "ClusterName", this.ClusterName);
            this.SetParamSimple(map, prefix + "TableGroupId", this.TableGroupId);
            this.SetParamSimple(map, prefix + "TableGroupName", this.TableGroupName);
            this.SetParamSimple(map, prefix + "KeyStruct", this.KeyStruct);
            this.SetParamSimple(map, prefix + "ValueStruct", this.ValueStruct);
            this.SetParamSimple(map, prefix + "ShardingKeySet", this.ShardingKeySet);
            this.SetParamSimple(map, prefix + "IndexStruct", this.IndexStruct);
            this.SetParamSimple(map, prefix + "ListElementNum", this.ListElementNum);
            this.SetParamArrayObj(map, prefix + "IdlFiles.", this.IdlFiles);
            this.SetParamSimple(map, prefix + "ReservedVolume", this.ReservedVolume);
            this.SetParamSimple(map, prefix + "ReservedReadQps", this.ReservedReadQps);
            this.SetParamSimple(map, prefix + "ReservedWriteQps", this.ReservedWriteQps);
            this.SetParamSimple(map, prefix + "TableSize", this.TableSize);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "UpdatedTime", this.UpdatedTime);
            this.SetParamSimple(map, prefix + "Memo", this.Memo);
            this.SetParamObj(map, prefix + "Error.", this.Error);
            this.SetParamSimple(map, prefix + "ApiAccessId", this.ApiAccessId);
            this.SetParamSimple(map, prefix + "SortFieldNum", this.SortFieldNum);
            this.SetParamSimple(map, prefix + "SortRule", this.SortRule);
            this.SetParamSimple(map, prefix + "DbClusterInfoStruct", this.DbClusterInfoStruct);
            this.SetParamSimple(map, prefix + "TxhBackupExpireDay", this.TxhBackupExpireDay);
            this.SetParamObj(map, prefix + "SyncTableInfo.", this.SyncTableInfo);
            this.SetParamSimple(map, prefix + "ShardNum", this.ShardNum);
        }
    }
}

