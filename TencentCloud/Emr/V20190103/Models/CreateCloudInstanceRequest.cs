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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class CreateCloudInstanceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例名称。</p><li>长度限制为6-36个字符。</li><li>只允许包含中文、字母、数字、-、_。</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>容器集群类型，取值范围</p><li>EMR容器集群实例: EMR-TKE</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterClass")]
        public string ClusterClass{ get; set; }

        /// <summary>
        /// <p>部署的组件列表，不同的EMR产品ID（ProductId：具体含义参考入参ProductId字段）对应不同可选组件列表，不同产品版本可选组件列表查询：<a href="https://cloud.tencent.com/document/product/589/20279">组件版本</a> ；</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Software")]
        public string[] Software{ get; set; }

        /// <summary>
        /// <p>容器平台类型，取值范围</p><li>EMR容器集群实例: tke</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlatFormType")]
        public string PlatFormType{ get; set; }

        /// <summary>
        /// <p>cos存储桶</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosBucket")]
        public string CosBucket{ get; set; }

        /// <summary>
        /// <p>容器集群id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EksClusterId")]
        public string EksClusterId{ get; set; }

        /// <summary>
        /// <p>产品Id，不同产品ID表示不同的EMR产品版本。取值范围：</p><li>60:表示EMR-TKE-V1.1.0</li><li>55:表示EMR-TKE-V1.0.1</li><li>52:表示EMR-TKE-V1.0.0</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductId")]
        public long? ProductId{ get; set; }

        /// <summary>
        /// <p>客户端token，唯一随机标识，时效5分钟，需要调用者指定 防止客户端重新创建资源，小于等于64个字符，例如 a9a90aa6fae36063280<br>示例值：a9a90aa6fae36063280</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientToken")]
        public string ClientToken{ get; set; }

        /// <summary>
        /// <p>访问TCLake所使用的角色</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TCLakeApplicationRole")]
        public string TCLakeApplicationRole{ get; set; }

        /// <summary>
        /// <p>私有网络相关信息配置。通过该参数可以指定私有网络的ID，子网ID等信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VPCSettings")]
        public VPCSettings VPCSettings{ get; set; }

        /// <summary>
        /// <p>所有组件角色及其对应的Pod资源请求信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudResources")]
        public CloudResource[] CloudResources{ get; set; }

        /// <summary>
        /// <p>安全组Id，为空默认创建新的安全组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SgId")]
        public string SgId{ get; set; }

        /// <summary>
        /// <p>元数据库信息<br>MetaDB信息，当MetaType选择EMR_NEW_META时，MetaDataJdbcUrl MetaDataUser MetaDataPass UnifyMetaInstanceId不用填<br>当MetaType选择EMR_EXIT_META时，填写UnifyMetaInstanceId<br>当MetaType选择USER_CUSTOM_META时，填写MetaDataJdbcUrl MetaDataUser MetaDataPass</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetaDBInfo")]
        public CustomMetaDBInfo MetaDBInfo{ get; set; }

        /// <summary>
        /// <p>标签信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>登录密码，LoginSettings中的Password字段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginSettings")]
        public LoginSettings LoginSettings{ get; set; }

        /// <summary>
        /// <p>共享服务信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalService")]
        public ExternalService[] ExternalService{ get; set; }

        /// <summary>
        /// <p>可用区id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public long? ZoneId{ get; set; }

        /// <summary>
        /// <p>数据库版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultMetaVersion")]
        public string DefaultMetaVersion{ get; set; }

        /// <summary>
        /// <p>是否开通审计</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedCdbAudit")]
        public long? NeedCdbAudit{ get; set; }

        /// <summary>
        /// <p>安全组来源IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SgIP")]
        public string SgIP{ get; set; }

        /// <summary>
        /// <p>额外容器相关配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerExtraConf")]
        public ContainerExtraConf ContainerExtraConf{ get; set; }

        /// <summary>
        /// <p>spark监控</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableSparkAppMonitorInfo")]
        public EnableSparkAppMonitorInfo EnableSparkAppMonitorInfo{ get; set; }

        /// <summary>
        /// <p>已有EMR资源节点组Id列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComputeResourceGroupIds")]
        public string[] ComputeResourceGroupIds{ get; set; }

        /// <summary>
        /// <p>是否开启实例保护</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TerminateProtection")]
        public bool? TerminateProtection{ get; set; }

        /// <summary>
        /// <p>是否启用emr-proxy</p><p>枚举值：</p><ul><li>true： 启用</li><li>false： 关闭</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableEmrProxy")]
        public bool? EnableEmrProxy{ get; set; }

        /// <summary>
        /// <p>日志存储服务实例id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogStoreID")]
        public string LogStoreID{ get; set; }

        /// <summary>
        /// <p>airflow目录源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AirflowDagSource")]
        public AirflowDagSourceInput AirflowDagSource{ get; set; }

        /// <summary>
        /// <p>airflow源凭证</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AirflowGitCredential")]
        public AirflowGitCredentialInput AirflowGitCredential{ get; set; }

        /// <summary>
        /// <p>多安全组绑定</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SgIds")]
        public string[] SgIds{ get; set; }

        /// <summary>
        /// <p>Prometheus实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrometheusInstanceId")]
        public string PrometheusInstanceId{ get; set; }

        /// <summary>
        /// <p>开启指标采集的服务</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricsCollectionServices")]
        public string[] MetricsCollectionServices{ get; set; }

        /// <summary>
        /// <p>开启日志采集的服务</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogCollectionServices")]
        public string[] LogCollectionServices{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "ClusterClass", this.ClusterClass);
            this.SetParamArraySimple(map, prefix + "Software.", this.Software);
            this.SetParamSimple(map, prefix + "PlatFormType", this.PlatFormType);
            this.SetParamSimple(map, prefix + "CosBucket", this.CosBucket);
            this.SetParamSimple(map, prefix + "EksClusterId", this.EksClusterId);
            this.SetParamSimple(map, prefix + "ProductId", this.ProductId);
            this.SetParamSimple(map, prefix + "ClientToken", this.ClientToken);
            this.SetParamSimple(map, prefix + "TCLakeApplicationRole", this.TCLakeApplicationRole);
            this.SetParamObj(map, prefix + "VPCSettings.", this.VPCSettings);
            this.SetParamArrayObj(map, prefix + "CloudResources.", this.CloudResources);
            this.SetParamSimple(map, prefix + "SgId", this.SgId);
            this.SetParamObj(map, prefix + "MetaDBInfo.", this.MetaDBInfo);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamObj(map, prefix + "LoginSettings.", this.LoginSettings);
            this.SetParamArrayObj(map, prefix + "ExternalService.", this.ExternalService);
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "DefaultMetaVersion", this.DefaultMetaVersion);
            this.SetParamSimple(map, prefix + "NeedCdbAudit", this.NeedCdbAudit);
            this.SetParamSimple(map, prefix + "SgIP", this.SgIP);
            this.SetParamObj(map, prefix + "ContainerExtraConf.", this.ContainerExtraConf);
            this.SetParamObj(map, prefix + "EnableSparkAppMonitorInfo.", this.EnableSparkAppMonitorInfo);
            this.SetParamArraySimple(map, prefix + "ComputeResourceGroupIds.", this.ComputeResourceGroupIds);
            this.SetParamSimple(map, prefix + "TerminateProtection", this.TerminateProtection);
            this.SetParamSimple(map, prefix + "EnableEmrProxy", this.EnableEmrProxy);
            this.SetParamSimple(map, prefix + "LogStoreID", this.LogStoreID);
            this.SetParamObj(map, prefix + "AirflowDagSource.", this.AirflowDagSource);
            this.SetParamObj(map, prefix + "AirflowGitCredential.", this.AirflowGitCredential);
            this.SetParamArraySimple(map, prefix + "SgIds.", this.SgIds);
            this.SetParamSimple(map, prefix + "PrometheusInstanceId", this.PrometheusInstanceId);
            this.SetParamArraySimple(map, prefix + "MetricsCollectionServices.", this.MetricsCollectionServices);
            this.SetParamArraySimple(map, prefix + "LogCollectionServices.", this.LogCollectionServices);
        }
    }
}

