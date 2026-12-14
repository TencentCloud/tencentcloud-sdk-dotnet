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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class DatasourceConnectionInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>数据源数字Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }

        /// <summary>
        /// <p>数据源字符串Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasourceConnectionId")]
        public string DatasourceConnectionId{ get; set; }

        /// <summary>
        /// <p>数据源名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasourceConnectionName")]
        public string DatasourceConnectionName{ get; set; }

        /// <summary>
        /// <p>数据源描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasourceConnectionDesc")]
        public string DatasourceConnectionDesc{ get; set; }

        /// <summary>
        /// <p>数据源类型，支持DataLakeCatalog、IcebergCatalog、Result、Mysql、HiveCos、HiveHdfs</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasourceConnectionType")]
        public string DatasourceConnectionType{ get; set; }

        /// <summary>
        /// <p>数据源属性</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasourceConnectionConfig")]
        public DatasourceConnectionConfig DatasourceConnectionConfig{ get; set; }

        /// <summary>
        /// <p>数据源状态：0（初始化）、1（成功）、-1（已删除）、-2（失败）、-3（删除中）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("State")]
        public long? State{ get; set; }

        /// <summary>
        /// <p>地域</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>用户AppId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }

        /// <summary>
        /// <p>数据源创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>数据源最近一次更新时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>数据源同步失败原因</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public string Message{ get; set; }

        /// <summary>
        /// <p>数据源绑定的计算引擎信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataEngines")]
        public DataEngineInfo[] DataEngines{ get; set; }

        /// <summary>
        /// <p>创建人</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserAlias")]
        public string UserAlias{ get; set; }

        /// <summary>
        /// <p>网络配置列表</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkConnectionSet")]
        public NetworkConnection[] NetworkConnectionSet{ get; set; }

        /// <summary>
        /// <p>连通性状态：0（未测试，默认）、1（正常）、2（失败）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectivityState")]
        public ulong? ConnectivityState{ get; set; }

        /// <summary>
        /// <p>连通性测试提示信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectivityTips")]
        public string ConnectivityTips{ get; set; }

        /// <summary>
        /// <p>自定义参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomConfig")]
        public CustomConfig[] CustomConfig{ get; set; }

        /// <summary>
        /// <p>是否允许回退</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowRollback")]
        public bool? AllowRollback{ get; set; }

        /// <summary>
        /// <p>当前 Catalog 场景的租户类型</p><p>枚举值：</p><ul><li>0： Hybris</li><li>1： TCC单租</li><li>2： TCC多租</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogTenantType")]
        public long? CatalogTenantType{ get; set; }

        /// <summary>
        /// <p>是否支持多租</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportTccMultiTenant")]
        public bool? SupportTccMultiTenant{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "DatasourceConnectionId", this.DatasourceConnectionId);
            this.SetParamSimple(map, prefix + "DatasourceConnectionName", this.DatasourceConnectionName);
            this.SetParamSimple(map, prefix + "DatasourceConnectionDesc", this.DatasourceConnectionDesc);
            this.SetParamSimple(map, prefix + "DatasourceConnectionType", this.DatasourceConnectionType);
            this.SetParamObj(map, prefix + "DatasourceConnectionConfig.", this.DatasourceConnectionConfig);
            this.SetParamSimple(map, prefix + "State", this.State);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "Message", this.Message);
            this.SetParamArrayObj(map, prefix + "DataEngines.", this.DataEngines);
            this.SetParamSimple(map, prefix + "UserAlias", this.UserAlias);
            this.SetParamArrayObj(map, prefix + "NetworkConnectionSet.", this.NetworkConnectionSet);
            this.SetParamSimple(map, prefix + "ConnectivityState", this.ConnectivityState);
            this.SetParamSimple(map, prefix + "ConnectivityTips", this.ConnectivityTips);
            this.SetParamArrayObj(map, prefix + "CustomConfig.", this.CustomConfig);
            this.SetParamSimple(map, prefix + "AllowRollback", this.AllowRollback);
            this.SetParamSimple(map, prefix + "CatalogTenantType", this.CatalogTenantType);
            this.SetParamSimple(map, prefix + "SupportTccMultiTenant", this.SupportTccMultiTenant);
        }
    }
}

